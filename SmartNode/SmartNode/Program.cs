using Logic.CaseRepository;
using Logic.FactoryInterface;
using Logic.Mapek;
using Logic.Models.DatabaseModels;
using Logic.Models.MapekModels;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;
using SmartNode.Factories;
using System.CommandLine;
using System.Reflection;
using System.Runtime.CompilerServices;
using VDS.RDF;
using VDS.RDF.Parsing;

[assembly: InternalsVisibleTo("TestProject")]

namespace SmartNode
{
    internal class Program
    {
        static async Task<int> Main(string[] args)
        {
            RootCommand rootCommand = new();
            Option<string> fileNameArg = new("--appsettings")
            {
                Description = "Which appsettings file to use."
            };
            rootCommand.Add(fileNameArg);
            Option<string> baseDirName = new("--basedir")
            {
                Description = "The base directory for models etc. Used as prefix for all relative paths in `appsettings`."
            };
            rootCommand.Add(baseDirName);

            ParseResult parseResult = rootCommand.Parse(args);
            string? settingsFile = parseResult.GetValue(fileNameArg);
            string? baseDir = parseResult.GetValue(baseDirName);

            var appSettings = settingsFile is not null ? Path.Combine("Properties", settingsFile) : Path.Combine("Properties", $"appsettings.json");

            var builder = Host.CreateApplicationBuilder(args);
            builder.Configuration.AddJsonFile(appSettings);

            var filepathArguments = builder.Configuration.GetSection("FilepathArguments").Get<FilepathArguments>();
            var coordinatorSettings = builder.Configuration.GetSection("CoordinatorSettings").Get<CoordinatorSettings>();
            var databaseSettings = builder.Configuration.GetSection("DatabaseSettings").Get<DatabaseSettings>();

            string? rootDirectory;
            try {
                var location = Directory.GetParent(Assembly.GetExecutingAssembly().Location);
                // Dispatch between binary release (e.g. in Docker) and in-IDE/workspace.
                rootDirectory = baseDir ?? location!.Parent!.Parent!.Parent!.Parent!.Parent!.FullName;
            } catch (NullReferenceException) {
                rootDirectory = ""; // Not the most elegant solution, but it'll do.
            }

            // TODO: we can use reflection for this.
            // Fix full paths.
            filepathArguments!.OntologyFilepath = Path.GetFullPath(Path.Combine(rootDirectory, filepathArguments.OntologyFilepath));
            filepathArguments.FmuDirectory = Path.GetFullPath(Path.Combine(rootDirectory, filepathArguments.FmuDirectory));
            filepathArguments.DataDirectory = Path.GetFullPath(Path.Combine(rootDirectory, filepathArguments.DataDirectory));
            filepathArguments.InferenceRulesFilepath = Path.GetFullPath(Path.Combine(rootDirectory, filepathArguments.InferenceRulesFilepath));
            filepathArguments.InstanceModelFilepath = Path.GetFullPath(Path.Combine(rootDirectory, filepathArguments.InstanceModelFilepath));
            filepathArguments.InferredModelFilepath = Path.GetFullPath(Path.Combine(rootDirectory, filepathArguments.InferredModelFilepath));
            filepathArguments.InferenceEngineFilepath = Path.GetFullPath(Path.Combine(rootDirectory, filepathArguments.InferenceEngineFilepath));

            // Register services here.
            builder.Services.AddLogging(loggingBuilder =>
            {
                loggingBuilder.ClearProviders();
                // loggingBuilder.SetMinimumLevel(LogLevel.Debug);
                loggingBuilder.AddConsole(options => options.TimestampFormat = "HH:mm:ss ");
            });
            var fusekiArguments = builder.Configuration.GetSection("FusekiArguments").Get<FusekiArguments>() ?? new FusekiArguments();

            // The instance model file only seeds the knowledge base in Fuseki; all further access goes through Fuseki.
            var initialInstanceModel = new Graph();
            new TurtleParser().Load(initialInstanceModel, filepathArguments.InstanceModelFilepath);
            // A base IRI would make the connector store the model in a named graph instead of the default graph.
            initialInstanceModel.BaseUri = null;
            var fc = fusekiArguments.InstanceModelUri;
            fc.DeleteGraph((string)null);
            fc.SaveGraph(initialInstanceModel);

            builder.Services.AddSingleton(filepathArguments);
            builder.Services.AddSingleton(fusekiArguments);
            builder.Services.AddSingleton(coordinatorSettings!);
            builder.Services.AddSingleton(databaseSettings!);
            // Register a factory to allow for dynamic constructor argument passing through DI.
            builder.Services.AddSingleton<IMongoClient, MongoClient>(serviceProvider => {
                var client = new MongoClient(databaseSettings!.ConnectionString);
                //var database = client.GetDatabase(databaseSettings.DatabaseName);

                // Commented out since this might not be our preferred default behavior.
                //database.DropCollection(databaseSettings.CollectionName);
                //client.DropDatabase(databaseSettings.DatabaseName);

                return client;
            });
            builder.Services.AddSingleton<ICaseRepository, CaseRepository>(serviceProvider => new CaseRepository(serviceProvider));
            // Make a default factory configuration here since one can't be registered inside the if statements below.
            builder.Services.AddSingleton(new FactoryConfiguration());
            builder.Services.AddSingleton<IFactory>(serviceProvider => {
                // TODO: if we have many more of these, it would be nicer putting them in a dictionary.
                if (coordinatorSettings!.Environment.Equals("roomM370")) {
                    return new RoomM370Factory(serviceProvider);
                } else if (coordinatorSettings.Environment.Equals("incubator")) {
                    return new IncubatorFactory(serviceProvider);
                } else if (coordinatorSettings.Environment.Equals("tam-scht")) {
                    return new TamSchtFactory(serviceProvider);
                } else {
                    throw new Exception($"No factory found for environment {coordinatorSettings.Environment}.");
                }
            });
            builder.Services.AddSingleton<IMapekMonitor, MapekMonitor>(serviceProvider => new MapekMonitor(serviceProvider));
            builder.Services.AddSingleton<IMapekPlan, MapekPlan>(serviceProvider => {
                return coordinatorSettings!.UseEuclid ? new EuclidMapekPlan(serviceProvider) : new MapekPlan(serviceProvider);
            });
            builder.Services.AddSingleton<IRuleBasedPlanner>(serviceProvider => {
                if (coordinatorSettings!.Planner!.Equals("bang-bang")) {
                    return new BangBangPlanner(serviceProvider);
                } else {
                    return new PriceAwareSimplePlanner(serviceProvider);
                }
            });
            builder.Services.AddSingleton<IMapekExecute, MapekExecute>(serviceProvider => new MapekExecute(serviceProvider));
            builder.Services.AddSingleton<IMapekKnowledge, MapekKnowledge>(serviceProvider => new MapekKnowledge(serviceProvider));
            builder.Services.AddSingleton<IMapekManager, MapekManager>(serviceprovider => new MapekManager(serviceprovider));

            using var host = builder.Build();

            var logger = host.Services.GetRequiredService<ILogger<Program>>();

            // Get an instance of the MAPE-K manager.
            var mapekManager = host.Services.GetRequiredService<IMapekManager>();

            // Start the loop.
            try
            {
                // Fire and forget.
                await mapekManager.StartLoop();
            }
            catch (Exception exception)
            {
                logger.LogCritical(exception, "Exception");
                throw;
            }

            // XXX review
            // host.Run();
            logger.LogInformation("MAPE-K ended.");
            return 0;
        }
    }
}

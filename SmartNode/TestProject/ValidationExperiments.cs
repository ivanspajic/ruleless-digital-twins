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
using System.Diagnostics;
using TestProject.Utilities;
using VDS.RDF;
using VDS.RDF.Parsing;

namespace TestProject {
    public class ValidationExperiments {
        [Theory(Explicit = true)]
        [ClassData(typeof(ValidationExperimentData))]
        public async Task RunAllExperiments(string snapshotFilename, int seed) {
            Debug.WriteLine("Running bang-bang.");
            await Run_BangBang_30_Cycles(snapshotFilename, seed);

            Debug.WriteLine("Running price-aware, rule-based controller.");
            await Run_PriceAwareRules_30_Cycles(snapshotFilename, seed);

            Debug.WriteLine("Running core 1 ahead 100 cycles CB on.");
            await Run_Ruleless_Core_1_Ahead_100_Cycles_Cb_On_Fuzziness_1_5(snapshotFilename, seed);
            await Run_Ruleless_Core_1_Ahead_100_Cycles_Cb_On_Fuzziness_1(snapshotFilename, seed);
            await Run_Ruleless_Core_1_Ahead_100_Cycles_Cb_On_Fuzziness_10(snapshotFilename, seed);
            await Run_Ruleless_Core_1_Ahead_100_Cycles_Cb_On_Fuzziness_2(snapshotFilename, seed);

            Debug.WriteLine("Running core 1 ahead 250 cycles CB on.");
            await Run_Ruleless_Core_1_Ahead_250_Cycles_Cb_On_Fuzziness_1_5(snapshotFilename, seed);
            await Run_Ruleless_Core_1_Ahead_250_Cycles_Cb_On_Fuzziness_1(snapshotFilename, seed);
            await Run_Ruleless_Core_1_Ahead_250_Cycles_Cb_On_Fuzziness_2(snapshotFilename, seed);

            Debug.WriteLine("Running core 1 ahead 30 cycles.");
            await Run_Ruleless_Core_1_Ahead_30_Cycles_Fuzziness_1(snapshotFilename, seed);
            await Run_Ruleless_Core_1_Ahead_30_Cycles_Fuzziness_2(snapshotFilename, seed);

            Debug.WriteLine("Running core 2 ahead 100 cycles CB on.");
            await Run_Ruleless_Core_2_Ahead_100_Cycles_Cb_On_Fuzziness_1_5(snapshotFilename, seed);
            await Run_Ruleless_Core_2_Ahead_100_Cycles_Cb_On_Fuzziness_1(snapshotFilename, seed);
            await Run_Ruleless_Core_2_Ahead_100_Cycles_Cb_On_Fuzziness_10(snapshotFilename, seed);
            await Run_Ruleless_Core_2_Ahead_100_Cycles_Cb_On_Fuzziness_2(snapshotFilename, seed);

            Debug.WriteLine("Running core 2 ahead 30 cycles.");
            await Run_Ruleless_Core_2_Ahead_30_Cycles_Fuzziness_1(snapshotFilename, seed);
            await Run_Ruleless_Core_2_Ahead_30_Cycles_Fuzziness_2(snapshotFilename, seed);

            Debug.WriteLine("Running core 3 ahead 30 cycles.");
            await Run_Ruleless_Core_3_Ahead_30_Cycles_Fuzziness_1(snapshotFilename, seed);
            await Run_Ruleless_Core_3_Ahead_30_Cycles_Fuzziness_2(snapshotFilename, seed);

            Debug.WriteLine("Running core 4 ahead 30 cycles.");
            await Run_Ruleless_Core_4_Ahead_30_Cycles_Fuzziness_1(snapshotFilename, seed);
            await Run_Ruleless_Core_4_Ahead_30_Cycles_Fuzziness_2(snapshotFilename, seed);

            Debug.WriteLine("Running reactive 1 ahead 30 cycles.");
            await Run_Ruleless_Reactive_1_Ahead_30_Cycles_Fuzziness_1(snapshotFilename, seed);
            await Run_Ruleless_Reactive_1_Ahead_30_Cycles_Fuzziness_2(snapshotFilename, seed);

            Debug.WriteLine("Running reactive 2 ahead 30 cycles.");
            await Run_Ruleless_Reactive_2_Ahead_30_Cycles_Fuzziness_1(snapshotFilename, seed);
            await Run_Ruleless_Reactive_2_Ahead_30_Cycles_Fuzziness_2(snapshotFilename, seed);

            Debug.WriteLine("Running reactive 3 ahead 30 cycles.");
            await Run_Ruleless_Reactive_3_Ahead_30_Cycles_Fuzziness_1(snapshotFilename, seed);
            await Run_Ruleless_Reactive_3_Ahead_30_Cycles_Fuzziness_2(snapshotFilename, seed);

            Debug.WriteLine("Running reactive 4 ahead 30 cycles.");
            await Run_Ruleless_Reactive_4_Ahead_30_Cycles_Fuzziness_1(snapshotFilename, seed);
            await Run_Ruleless_Reactive_4_Ahead_30_Cycles_Fuzziness_2(snapshotFilename, seed);
        }

        [Theory(Explicit = true)]
        [ClassData(typeof(ValidationExperimentData))]
        public async Task Run_BangBang_30_Cycles(string snapshotFilename, int seed) {
            try {    
                var configurationFile = "appsettings-bang-bang-30-cycles.json";

                using var host = SetupAndGetHost(configurationFile);
                var manager = host.Services.GetRequiredService<IMapekManager>();

                await manager.StartLoop();
            } catch (Exception exception) {
                Debug.WriteLine(exception.Message);
                Debug.WriteLine(exception.InnerException?.Message);

                throw;
            }
        }

        [Theory(Explicit = true)]
        [ClassData(typeof(ValidationExperimentData))]
        public async Task Run_PriceAwareRules_30_Cycles(string snapshotFilename, int seed) {
            try {
                var configurationFile = "appsettings-price-aware-rules-30-cycles.json";

                using var host = SetupAndGetHost(configurationFile);
                var manager = host.Services.GetRequiredService<IMapekManager>();

                await manager.StartLoop();
            } catch (Exception exception) {
                Debug.WriteLine(exception.Message);
                Debug.WriteLine(exception.InnerException?.Message);

                throw;
            }
        }

        [Theory(Explicit = true)]
        [ClassData(typeof(ValidationExperimentData))]
        public async Task Run_Ruleless_Core_1_Ahead_100_Cycles_Cb_On_Fuzziness_1_5(string snapshotFilename, int seed) {
            try {
                var configurationFile = "appsettings-ruleless-core-1-ahead-100-cycles-cb-on-fuzziness-1.5.json";

                using var host = SetupAndGetHost(configurationFile);
                var manager = host.Services.GetRequiredService<IMapekManager>();

                await manager.StartLoop();
            } catch (Exception exception) {
                Debug.WriteLine(exception.Message);
                Debug.WriteLine(exception.InnerException?.Message);

                throw;
            }
        }

        [Theory(Explicit = true)]
        [ClassData(typeof(ValidationExperimentData))]
        public async Task Run_Ruleless_Core_1_Ahead_100_Cycles_Cb_On_Fuzziness_1(string snapshotFilename, int seed) {
            try {
                var configurationFile = "appsettings-ruleless-core-1-ahead-100-cycles-cb-on-fuzziness-1.json";

                using var host = SetupAndGetHost(configurationFile);
                var manager = host.Services.GetRequiredService<IMapekManager>();

                await manager.StartLoop();
            } catch (Exception exception) {
                Debug.WriteLine(exception.Message);
                Debug.WriteLine(exception.InnerException?.Message);

                throw;
            }
        }

        [Theory(Explicit = true)]
        [ClassData(typeof(ValidationExperimentData))]
        public async Task Run_Ruleless_Core_1_Ahead_100_Cycles_Cb_On_Fuzziness_10(string snapshotFilename, int seed) {
            try {
                var configurationFile = "appsettings-ruleless-core-1-ahead-100-cycles-cb-on-fuzziness-10.json";

                using var host = SetupAndGetHost(configurationFile);
                var manager = host.Services.GetRequiredService<IMapekManager>();

                await manager.StartLoop();
            } catch (Exception exception) {
                Debug.WriteLine(exception.Message);
                Debug.WriteLine(exception.InnerException?.Message);

                throw;
            }
        }

        [Theory(Explicit = true)]
        [ClassData(typeof(ValidationExperimentData))]
        public async Task Run_Ruleless_Core_1_Ahead_100_Cycles_Cb_On_Fuzziness_2(string snapshotFilename, int seed) {
            try {
                var configurationFile = "appsettings-ruleless-core-1-ahead-100-cycles-cb-on-fuzziness-2.json";

                using var host = SetupAndGetHost(configurationFile);
                var manager = host.Services.GetRequiredService<IMapekManager>();

                await manager.StartLoop();
            } catch (Exception exception) {
                Debug.WriteLine(exception.Message);
                Debug.WriteLine(exception.InnerException?.Message);

                throw;
            }
        }

        [Theory(Explicit = true)]
        [ClassData(typeof(ValidationExperimentData))]
        public async Task Run_Ruleless_Core_1_Ahead_250_Cycles_Cb_On_Fuzziness_1_5(string snapshotFilename, int seed) {
            try {
                var configurationFile = "appsettings-ruleless-core-1-ahead-250-cycles-cb-on-fuzziness-1.5.json";

                using var host = SetupAndGetHost(configurationFile);
                var manager = host.Services.GetRequiredService<IMapekManager>();

                await manager.StartLoop();
            } catch (Exception exception) {
                Debug.WriteLine(exception.Message);
                Debug.WriteLine(exception.InnerException?.Message);

                throw;
            }
        }

        [Theory(Explicit = true)]
        [ClassData(typeof(ValidationExperimentData))]
        public async Task Run_Ruleless_Core_1_Ahead_250_Cycles_Cb_On_Fuzziness_1(string snapshotFilename, int seed) {
            try {
                var configurationFile = "appsettings-ruleless-core-1-ahead-250-cycles-cb-on-fuzziness-1.json";

                using var host = SetupAndGetHost(configurationFile);
                var manager = host.Services.GetRequiredService<IMapekManager>();

                await manager.StartLoop();
            } catch (Exception exception) {
                Debug.WriteLine(exception.Message);
                Debug.WriteLine(exception.InnerException?.Message);

                throw;
            }
        }

        [Theory(Explicit = true)]
        [ClassData(typeof(ValidationExperimentData))]
        public async Task Run_Ruleless_Core_1_Ahead_250_Cycles_Cb_On_Fuzziness_2(string snapshotFilename, int seed) {
            try {
                var configurationFile = "appsettings-ruleless-core-1-ahead-250-cycles-cb-on-fuzziness-2.json";

                using var host = SetupAndGetHost(configurationFile);
                var manager = host.Services.GetRequiredService<IMapekManager>();

                await manager.StartLoop();
            } catch (Exception exception) {
                Debug.WriteLine(exception.Message);
                Debug.WriteLine(exception.InnerException?.Message);

                throw;
            }
        }

        [Theory(Explicit = true)]
        [ClassData(typeof(ValidationExperimentData))]
        public async Task Run_Ruleless_Core_1_Ahead_30_Cycles_Fuzziness_1(string snapshotFilename, int seed) {
            try {
                var configurationFile = "appsettings-ruleless-core-1-ahead-30-cycles-fuzziness-1.json";

                using var host = SetupAndGetHost(configurationFile);
                var manager = host.Services.GetRequiredService<IMapekManager>();

                await manager.StartLoop();
            } catch (Exception exception) {
                Debug.WriteLine(exception.Message);
                Debug.WriteLine(exception.InnerException?.Message);

                throw;
            }
        }

        [Theory(Explicit = true)]
        [ClassData(typeof(ValidationExperimentData))]
        public async Task Run_Ruleless_Core_1_Ahead_30_Cycles_Fuzziness_2(string snapshotFilename, int seed) {
            try {
                var configurationFile = "appsettings-ruleless-core-1-ahead-30-cycles-fuzziness-2.json";

                using var host = SetupAndGetHost(configurationFile);
                var manager = host.Services.GetRequiredService<IMapekManager>();

                await manager.StartLoop();
            } catch (Exception exception) {
                Debug.WriteLine(exception.Message);
                Debug.WriteLine(exception.InnerException?.Message);

                throw;
            }
        }

        [Theory(Explicit = true)]
        [ClassData(typeof(ValidationExperimentData))]
        public async Task Run_Ruleless_Core_2_Ahead_100_Cycles_Cb_On_Fuzziness_1_5(string snapshotFilename, int seed) {
            try {
                var configurationFile = "appsettings-ruleless-core-2-ahead-100-cycles-cb-on-fuzziness-1.5.json";

                using var host = SetupAndGetHost(configurationFile);
                var manager = host.Services.GetRequiredService<IMapekManager>();

                await manager.StartLoop();
            } catch (Exception exception) {
                Debug.WriteLine(exception.Message);
                Debug.WriteLine(exception.InnerException?.Message);

                throw;
            }
        }

        [Theory(Explicit = true)]
        [ClassData(typeof(ValidationExperimentData))]
        public async Task Run_Ruleless_Core_2_Ahead_100_Cycles_Cb_On_Fuzziness_1(string snapshotFilename, int seed) {
            try {
                var configurationFile = "appsettings-ruleless-core-2-ahead-100-cycles-cb-on-fuzziness-1.json";

                using var host = SetupAndGetHost(configurationFile);
                var manager = host.Services.GetRequiredService<IMapekManager>();

                await manager.StartLoop();
            } catch (Exception exception) {
                Debug.WriteLine(exception.Message);
                Debug.WriteLine(exception.InnerException?.Message);

                throw;
            }
        }

        [Theory(Explicit = true)]
        [ClassData(typeof(ValidationExperimentData))]
        public async Task Run_Ruleless_Core_2_Ahead_100_Cycles_Cb_On_Fuzziness_10(string snapshotFilename, int seed) {
            try {
                var configurationFile = "appsettings-ruleless-core-2-ahead-100-cycles-cb-on-fuzziness-10.json";

                using var host = SetupAndGetHost(configurationFile);
                var manager = host.Services.GetRequiredService<IMapekManager>();

                await manager.StartLoop();
            } catch (Exception exception) {
                Debug.WriteLine(exception.Message);
                Debug.WriteLine(exception.InnerException?.Message);

                throw;
            }
        }

        [Theory(Explicit = true)]
        [ClassData(typeof(ValidationExperimentData))]
        public async Task Run_Ruleless_Core_2_Ahead_100_Cycles_Cb_On_Fuzziness_2(string snapshotFilename, int seed) {
            try {
                var configurationFile = "appsettings-ruleless-core-2-ahead-100-cycles-cb-on-fuzziness-2.json";

                using var host = SetupAndGetHost(configurationFile);
                var manager = host.Services.GetRequiredService<IMapekManager>();

                await manager.StartLoop();
            } catch (Exception exception) {
                Debug.WriteLine(exception.Message);
                Debug.WriteLine(exception.InnerException?.Message);

                throw;
            }
        }

        [Theory(Explicit = true)]
        [ClassData(typeof(ValidationExperimentData))]
        public async Task Run_Ruleless_Core_2_Ahead_30_Cycles_Fuzziness_1(string snapshotFilename, int seed) {
            try {
                var configurationFile = "appsettings-ruleless-core-2-ahead-30-cycles-fuzziness-1.json";

                using var host = SetupAndGetHost(configurationFile);
                var manager = host.Services.GetRequiredService<IMapekManager>();

                await manager.StartLoop();
            } catch (Exception exception) {
                Debug.WriteLine(exception.Message);
                Debug.WriteLine(exception.InnerException?.Message);

                throw;
            }
        }

        [Theory(Explicit = true)]
        [ClassData(typeof(ValidationExperimentData))]
        public async Task Run_Ruleless_Core_2_Ahead_30_Cycles_Fuzziness_2(string snapshotFilename, int seed) {
            try {
                var configurationFile = "appsettings-ruleless-core-2-ahead-30-cycles-fuzziness-2.json";

                using var host = SetupAndGetHost(configurationFile);
                var manager = host.Services.GetRequiredService<IMapekManager>();

                await manager.StartLoop();
            } catch (Exception exception) {
                Debug.WriteLine(exception.Message);
                Debug.WriteLine(exception.InnerException?.Message);

                throw;
            }
        }

        [Theory(Explicit = true)]
        [ClassData(typeof(ValidationExperimentData))]
        public async Task Run_Ruleless_Core_3_Ahead_30_Cycles_Fuzziness_1(string snapshotFilename, int seed) {
            try {
                var configurationFile = "appsettings-ruleless-core-3-ahead-30-cycles-fuzziness-1.json";

                using var host = SetupAndGetHost(configurationFile);
                var manager = host.Services.GetRequiredService<IMapekManager>();

                await manager.StartLoop();
            } catch (Exception exception) {
                Debug.WriteLine(exception.Message);
                Debug.WriteLine(exception.InnerException?.Message);

                throw;
            }
        }

        [Theory(Explicit = true)]
        [ClassData(typeof(ValidationExperimentData))]
        public async Task Run_Ruleless_Core_3_Ahead_30_Cycles_Fuzziness_2(string snapshotFilename, int seed) {
            try {
                var configurationFile = "appsettings-ruleless-core-3-ahead-30-cycles-fuzziness-2.json";

                using var host = SetupAndGetHost(configurationFile);
                var manager = host.Services.GetRequiredService<IMapekManager>();

                await manager.StartLoop();
            } catch (Exception exception) {
                Debug.WriteLine(exception.Message);
                Debug.WriteLine(exception.InnerException?.Message);

                throw;
            }
        }

        [Theory(Explicit = true)]
        [ClassData(typeof(ValidationExperimentData))]
        public async Task Run_Ruleless_Core_4_Ahead_30_Cycles_Fuzziness_1(string snapshotFilename, int seed) {
            try {
                var configurationFile = "appsettings-ruleless-core-4-ahead-30-cycles-fuzziness-1.json";

                using var host = SetupAndGetHost(configurationFile);
                var manager = host.Services.GetRequiredService<IMapekManager>();

                await manager.StartLoop();
            } catch (Exception exception) {
                Debug.WriteLine(exception.Message);
                Debug.WriteLine(exception.InnerException?.Message);

                throw;
            }
        }

        [Theory(Explicit = true)]
        [ClassData(typeof(ValidationExperimentData))]
        public async Task Run_Ruleless_Core_4_Ahead_30_Cycles_Fuzziness_2(string snapshotFilename, int seed) {
            try {
                var configurationFile = "appsettings-ruleless-core-4-ahead-30-cycles-fuzziness-2.json";

                using var host = SetupAndGetHost(configurationFile);
                var manager = host.Services.GetRequiredService<IMapekManager>();

                await manager.StartLoop();
            } catch (Exception exception) {
                Debug.WriteLine(exception.Message);
                Debug.WriteLine(exception.InnerException?.Message);

                throw;
            }
        }

        [Theory(Explicit = true)]
        [ClassData(typeof(ValidationExperimentData))]
        public async Task Run_Ruleless_Reactive_1_Ahead_30_Cycles_Fuzziness_1(string snapshotFilename, int seed) {
            try {
                var configurationFile = "appsettings-ruleless-reactive-1-ahead-30-cycles-fuzziness-1.json";

                using var host = SetupAndGetHost(configurationFile);
                var manager = host.Services.GetRequiredService<IMapekManager>();

                await manager.StartLoop();
            } catch (Exception exception) {
                Debug.WriteLine(exception.Message);
                Debug.WriteLine(exception.InnerException?.Message);

                throw;
            }
        }

        [Theory(Explicit = true)]
        [ClassData(typeof(ValidationExperimentData))]
        public async Task Run_Ruleless_Reactive_1_Ahead_30_Cycles_Fuzziness_2(string snapshotFilename, int seed) {
            try {
                var configurationFile = "appsettings-ruleless-reactive-1-ahead-30-cycles-fuzziness-2.json";

                using var host = SetupAndGetHost(configurationFile);
                var manager = host.Services.GetRequiredService<IMapekManager>();

                await manager.StartLoop();
            } catch (Exception exception) {
                Debug.WriteLine(exception.Message);
                Debug.WriteLine(exception.InnerException?.Message);

                throw;
            }
        }

        [Theory(Explicit = true)]
        [ClassData(typeof(ValidationExperimentData))]
        public async Task Run_Ruleless_Reactive_2_Ahead_30_Cycles_Fuzziness_1(string snapshotFilename, int seed) {
            try {
                var configurationFile = "appsettings-ruleless-reactive-2-ahead-30-cycles-fuzziness-1.json";

                using var host = SetupAndGetHost(configurationFile);
                var manager = host.Services.GetRequiredService<IMapekManager>();

                await manager.StartLoop();
            } catch (Exception exception) {
                Debug.WriteLine(exception.Message);
                Debug.WriteLine(exception.InnerException?.Message);

                throw;
            }
        }

        [Theory(Explicit = true)]
        [ClassData(typeof(ValidationExperimentData))]
        public async Task Run_Ruleless_Reactive_2_Ahead_30_Cycles_Fuzziness_2(string snapshotFilename, int seed) {
            try {
                var configurationFile = "appsettings-ruleless-reactive-2-ahead-30-cycles-fuzziness-2.json";

                using var host = SetupAndGetHost(configurationFile);
                var manager = host.Services.GetRequiredService<IMapekManager>();

                await manager.StartLoop();
            } catch (Exception exception) {
                Debug.WriteLine(exception.Message);
                Debug.WriteLine(exception.InnerException?.Message);

                throw;
            }   
        }

        [Theory(Explicit = true)]
        [ClassData(typeof(ValidationExperimentData))]
        public async Task Run_Ruleless_Reactive_3_Ahead_30_Cycles_Fuzziness_1(string snapshotFilename, int seed) {
            try {
                var configurationFile = "appsettings-ruleless-reactive-3-ahead-30-cycles-fuzziness-1.json";

                using var host = SetupAndGetHost(configurationFile);
                var manager = host.Services.GetRequiredService<IMapekManager>();

                await manager.StartLoop();
            } catch (Exception exception) {
                Debug.WriteLine(exception.Message);
                Debug.WriteLine(exception.InnerException?.Message);

                throw;
            }
        }

        [Theory(Explicit = true)]
        [ClassData(typeof(ValidationExperimentData))]
        public async Task Run_Ruleless_Reactive_3_Ahead_30_Cycles_Fuzziness_2(string snapshotFilename, int seed) {
            try {
                var configurationFile = "appsettings-ruleless-reactive-3-ahead-30-cycles-fuzziness-2.json";

                using var host = SetupAndGetHost(configurationFile);
                var manager = host.Services.GetRequiredService<IMapekManager>();

                await manager.StartLoop();
            } catch (Exception exception) {
                Debug.WriteLine(exception.Message);
                Debug.WriteLine(exception.InnerException?.Message);

                throw;
            }
        }

        [Theory(Explicit = true)]
        [ClassData(typeof(ValidationExperimentData))]
        public async Task Run_Ruleless_Reactive_4_Ahead_30_Cycles_Fuzziness_1(string snapshotFilename, int seed) {
            try {
                var configurationFile = "appsettings-ruleless-reactive-4-ahead-30-cycles-fuzziness-1.json";

                using var host = SetupAndGetHost(configurationFile);
                var manager = host.Services.GetRequiredService<IMapekManager>();

                await manager.StartLoop();
            } catch (Exception exception) {
                Debug.WriteLine(exception.Message);
                Debug.WriteLine(exception.InnerException?.Message);

                throw;
            }
        }

        [Theory(Explicit = true)]
        [ClassData(typeof(ValidationExperimentData))]
        public async Task Run_Ruleless_Reactive_4_Ahead_30_Cycles_Fuzziness_2(string snapshotFilename, int seed) {
            try {
                var configurationFile = "appsettings-ruleless-reactive-4-ahead-30-cycles-fuzziness-2.json";

                using var host = SetupAndGetHost(configurationFile);
                var manager = host.Services.GetRequiredService<IMapekManager>();

                await manager.StartLoop();
            } catch (Exception exception) {
                Debug.WriteLine(exception.Message);
                Debug.WriteLine(exception.InnerException?.Message);

                throw;
            }
        }

        private IHost SetupAndGetHost(string configurationFile) {
            var appSettings = Path.Combine("Properties", configurationFile);
            var builder = Host.CreateApplicationBuilder();
            builder.Configuration.AddJsonFile(appSettings);

            var filepathArguments = builder.Configuration.GetSection("FilepathArguments").Get<FilepathArguments>();
            var coordinatorSettings = builder.Configuration.GetSection("CoordinatorSettings").Get<CoordinatorSettings>();
            var databaseSettings = builder.Configuration.GetSection("DatabaseSettings").Get<DatabaseSettings>();
            var fusekiArguments = builder.Configuration.GetSection("FusekiArguments").Get<FusekiArguments>() ?? new FusekiArguments();

            // TODO: we can use reflection for this.
            // Fix full paths.
            filepathArguments!.OntologyFilepath = Path.GetFullPath(Path.Combine(ValidationExperimentData.BaseDirectory, filepathArguments.OntologyFilepath));
            filepathArguments.FmuDirectory = Path.GetFullPath(Path.Combine(ValidationExperimentData.BaseDirectory, filepathArguments.FmuDirectory));
            filepathArguments.DataDirectory = Path.GetFullPath(Path.Combine(ValidationExperimentData.BaseDirectory, filepathArguments.DataDirectory));
            filepathArguments.InferenceRulesFilepath = Path.GetFullPath(Path.Combine(ValidationExperimentData.BaseDirectory, filepathArguments.InferenceRulesFilepath));
            filepathArguments.InstanceModelFilepath = Path.GetFullPath(Path.Combine(ValidationExperimentData.BaseDirectory, filepathArguments.InstanceModelFilepath));
            filepathArguments.InferredModelFilepath = Path.GetFullPath(Path.Combine(ValidationExperimentData.BaseDirectory, filepathArguments.InferredModelFilepath));
            filepathArguments.InferenceEngineFilepath = Path.GetFullPath(Path.Combine(ValidationExperimentData.BaseDirectory, filepathArguments.InferenceEngineFilepath));

            // Register services here.
            builder.Services.AddLogging(loggingBuilder => {
                loggingBuilder.ClearProviders();
                // loggingBuilder.SetMinimumLevel(LogLevel.Debug);
                loggingBuilder.AddConsole(options => options.TimestampFormat = "HH:mm:ss ");
            });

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
                var database = client.GetDatabase(databaseSettings.DatabaseName);

                database.DropCollection(databaseSettings.CollectionName);
                client.DropDatabase(databaseSettings.DatabaseName);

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
            builder.Services.AddSingleton<IRuleBasedPlanner, BangBangPlanner>(serviceProvider => new BangBangPlanner(serviceProvider));
            builder.Services.AddSingleton<IMapekExecute, MapekExecute>(serviceProvider => new MapekExecute(serviceProvider));
            builder.Services.AddSingleton<IMapekKnowledge, MapekKnowledge>(serviceProvider => new MapekKnowledge(serviceProvider));
            builder.Services.AddSingleton<IMapekManager, MapekManager>(serviceprovider => new MapekManager(serviceprovider));

            return builder.Build();
        }
    }
}

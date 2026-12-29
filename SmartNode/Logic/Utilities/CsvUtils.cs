using CsvHelper;
using CsvHelper.Configuration;
using Logic.Mapek;
using Logic.Models.OntologicalModels;
using System.Globalization;

namespace Logic.Utilities
{
    internal static class CsvUtils
    {
        private const string FileName = "log.csv";

        public static void WritePropertyStatesToCsv(string directoryPath,
            int roundNumber,
            IDictionary<string, ConfigurableParameter> configurableParameterKeyValuePairs,
            IDictionary<string, Property> propertyKeyValuePairs,
            IEnumerable<Models.OntologicalModels.Action> simulationActions,
            params (string Name, object Value)[] nameValueTuples)
        {
            var tupleCollection = new List<(string, object)>();

            // Handle Properties.
            foreach (var propertyKeyValuePair in propertyKeyValuePairs)
            {
                var simpleName = MapekUtilities.GetSimpleName(propertyKeyValuePair.Key);
                tupleCollection.Add((simpleName, propertyKeyValuePair.Value.Value));
            }

            // Handle ConfigurableParameters.
            foreach (var configurableParameterKeyValuePair in configurableParameterKeyValuePairs)
            {
                var simpleName = MapekUtilities.GetSimpleName(configurableParameterKeyValuePair.Key);
                tupleCollection.Add((simpleName, configurableParameterKeyValuePair.Value.Value));
            }

            // Handle Actuators.
            foreach (var action in simulationActions) {
                string simpleName;
                object newStateOrValue;
                if (action is ActuationAction actuationAction) {
                    simpleName = MapekUtilities.GetSimpleName(actuationAction.Actuator.Name);
                    newStateOrValue = actuationAction.NewStateValue;
                } else {
                    var reconfigurationAction = (ReconfigurationAction)action;
                    simpleName = MapekUtilities.GetSimpleName(reconfigurationAction.ConfigurableParameter.Name);
                    newStateOrValue = reconfigurationAction.NewParameterValue;
                }

                tupleCollection.Add(new(simpleName, newStateOrValue));
            }

            // Handle custom properties and values.
            foreach (var nameValueTuple in nameValueTuples) {
                tupleCollection.Add(nameValueTuple);
            }

            // Ensure the tuple collection is always ordered alphabetically by key. This helps us avoid introducing state to this class while preserving logging
            // property order in the .csv file! :)
            var orderedTupleCollection = tupleCollection.OrderBy(item => item.Item1, StringComparer.OrdinalIgnoreCase);

            WritePropertyState(Path.Combine(directoryPath, FileName), roundNumber, orderedTupleCollection);
        }

        private static void WritePropertyState(string filepath, int roundNumber, IEnumerable<(string PropertyName, object PropertyValue)> tupleCollection) {
            CsvWriter csvWriter;

            if (!File.Exists(filepath)) {
                csvWriter = GetCsvWriterFromFileMode(filepath, FileMode.Create);

                csvWriter.WriteField("RoundNumber");

                foreach (var tuple in tupleCollection) {
                    csvWriter.WriteField(tuple.PropertyName);
                }
            } else {
                csvWriter = GetCsvWriterFromFileMode(filepath, FileMode.Append);
            }

            csvWriter.NextRecord();

            csvWriter.WriteField(roundNumber);
            foreach (var tuple in tupleCollection) {
                csvWriter.WriteField(tuple.PropertyValue);
            }

            csvWriter.Flush();
            csvWriter.Dispose();
        }

        private static CsvWriter GetCsvWriterFromFileMode(string filePath, FileMode fileMode) {
            var directoryPath = Path.GetDirectoryName(filePath);
            if (!Directory.Exists(directoryPath)) {
                Directory.CreateDirectory(directoryPath!);
            }

            var stream = File.Open(filePath, fileMode);
            var streamWriter = new StreamWriter(stream);
            var csvHelperConfiguration = new CsvConfiguration(CultureInfo.InvariantCulture) {
                HasHeaderRecord = true,
                Delimiter = ","
            };

            return new CsvWriter(streamWriter, csvHelperConfiguration);
        }
    }
}
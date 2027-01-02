using Logic.Models.MapekModels;
using Logic.Models.OntologicalModels;
using Lucene.Net.Search;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Logic.Mapek {
    public class PriceAwareSimplePlanner : IRuleBasedPlanner {
        private readonly ILogger<PriceAwareSimplePlanner> _logger;

        // Hard-coded OptimalConditions bounds help avoid unnecessary ontological expression complexity. These reflect the same OptimalConditions present in the M370
        // instance model and are enough for this proof of concept.
        private const double MaximumOfficeTemperature = 22.0;
        private const double MinimumOfficeTemperature = 18.0;
        private const double MaximumOfficeHumidity = 50.0;
        private const double MinimumOfficeHumidity = 30.0;

        private const string HeaterName = "http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#Heater";
        private const string FloorHeatingName = "http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#FloorHeating";
        private const string DehumidifierName = "http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#Dehumidifier";
        private const string RoomTemperatureName = "http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#RoomTemperature";
        private const string RoomHumidityName = "http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#RoomHumidity";
        private const string PriceName = "http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#Price";

        public PriceAwareSimplePlanner(IServiceProvider serviceProvider) {
            _logger = serviceProvider.GetRequiredService<ILogger<PriceAwareSimplePlanner>>();
        }

        public Simulation Plan(Cache cache) {
            _logger.LogInformation("Firing the price-aware, rule-based controller.");

            var heater = cache.Actuators[HeaterName];
            var floorHeating = cache.Actuators[FloorHeatingName];
            var dehumidifier = cache.Actuators[DehumidifierName];

            var officeTemperature = (double)cache.PropertyCache.Properties[RoomTemperatureName].Value;
            var officeHumidity = (double)cache.PropertyCache.Properties[RoomHumidityName].Value;
            var currentPrice = (double)cache.PropertyCache.Properties[PriceName].Value;

            // TODO: figure out the actual rules. If we base our rules on subjective price levels (low, medium, high), it only seems fair to do the
            // same based on how much an OC is violated.


            var simulation = new Simulation(cache.PropertyCache) {
                Actions = new List<Models.OntologicalModels.Action>() {
                    new ActuationAction {
                        Name = "Heater_" + heater.State!.ToString(),
                        Actuator = heater,
                        NewStateValue = heater.State
                    },
                    new ActuationAction {
                        Name = "FloorHeating_" + floorHeating.State!.ToString(),
                        Actuator = floorHeating,
                        NewStateValue = floorHeating.State
                    },
                    new ActuationAction {
                        Name = "Dehumidifier_" + dehumidifier.State!.ToString(),
                        Actuator = dehumidifier,
                        NewStateValue = dehumidifier.State
                    }
                }
            };

            _logger.LogInformation("Generated decision.");

            return simulation;
        }
    }
}

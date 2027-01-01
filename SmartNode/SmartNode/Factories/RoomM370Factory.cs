using Implementations.Actuators.RoomM370;
using Implementations.Sensors.CustomPiece;
using Implementations.Sensors.Fakepool;
using Implementations.Sensors.RoomM370;
using Implementations.SimulatedTwinningTargets;
using Implementations.SoftwareComponents;
using Logic.FactoryInterface;
using Logic.TTComponentInterfaces;
using Microsoft.Extensions.DependencyInjection;

namespace SmartNode.Factories {
    public class RoomM370Factory : AbstractFactory, IFactory {
        private static DummyRoomM370? _dummyRoomM370;
        private static FactoryConfiguration? _factoryConfiguration;

        public RoomM370Factory(IServiceProvider serviceProvider) : this(Wrapper(serviceProvider)) { }

        private RoomM370Factory(Wrapped w) : base(w.ServiceProvider) { }

        // Make sure that we always have the TT initialised.
        // Inspired by https://stackoverflow.com/q/12051/60462.
        private static Wrapped Wrapper(IServiceProvider serviceProvider) {
            // This should probably just have the TT registered as a service in the service provider.
            _factoryConfiguration = serviceProvider.GetRequiredService<FactoryConfiguration>();
            _dummyRoomM370 ??= new DummyRoomM370(serviceProvider, _factoryConfiguration.RoomM370Seed);
            return new Wrapped(serviceProvider);
        }

        private readonly record struct Wrapped(IServiceProvider ServiceProvider);

        protected override IDictionary<string, IActuator> MakeActuatorMap(IServiceProvider serviceProvider) {
            return new Dictionary<string, IActuator> {
                {
                    "http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#Heater",
                    new DummyHeater("http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#Heater", _dummyRoomM370)
                },
                {
                    "http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#FloorHeating",
                    new DummyFloorHeating("http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#FloorHeating", _dummyRoomM370)
                },
                {
                    "http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#Dehumidifier",
                    new DummyDehumidifier("http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#Dehumidifier", _dummyRoomM370)
                },
                { // [VS] Abuse -- input for FMU which does not have a TT
                    "http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#FakepoolStepActuator",
                    new DummyDehumidifier("http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#FakepoolStepActuator", _dummyRoomM370)
                }
            };
        }

        protected override IDictionary<string, IConfigurableParameter> MakeConfigurableParameterMap(IServiceProvider serviceProvider) {
            return new Dictionary<string, IConfigurableParameter> {
                {
                "http://www.semanticweb.org/ispa/ontologies/2025/instance-model-2/BucketSize",
                new DummyConfigurableParameter("http://www.semanticweb.org/ispa/ontologies/2025/instance-model-2/BucketSize")
                },
                {
                    "http://www.semanticweb.org/ispa/ontologies/2025/instance-model-2/Epsilon",
                    new DummyConfigurableParameter("http://www.semanticweb.org/ispa/ontologies/2025/instance-model-2/Epsilon")
                }
            };
        }

        protected override IDictionary<(string, string), ISensor> MakeSensorMap(IServiceProvider serviceProvider) {
            return new Dictionary<(string, string), ISensor>() {
                {
                    ("http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#SoftSensor1",
                    "http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#SoftSensor1Algorithm"),
                    new TemperatureSensor("http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#SoftSensor1Algorithm",
                        "http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#SoftSensor1",
                        _dummyRoomM370)
                },
                {
                    ("http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#TemperatureSensor2",
                    "http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#TemperatureSensor2Procedure"),
                    new TemperatureSensor("http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#TemperatureSensor2Procedure",
                        "http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#TemperatureSensor2",
                        _dummyRoomM370)
                },
                {
                    ("http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#TemperatureSensor1",
                    "http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#TemperatureSensor1Procedure"),
                    new TemperatureSensor("http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#TemperatureSensor1Procedure",
                        "http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#TemperatureSensor1",
                        _dummyRoomM370)
                },
                {
                    ("http://www.semanticweb.org/ispa/ontologies/2025/instance-model-2/CustomPieceSoftSensor",
                    "http://www.semanticweb.org/ispa/ontologies/2025/instance-model-2/CompressionRatioAlgorithm"),
                    new DummySensor("http://www.semanticweb.org/ispa/ontologies/2025/instance-model-2/CompressionRatioAlgorithm",
                        "http://www.semanticweb.org/ispa/ontologies/2025/instance-model-2/CustomPieceSoftSensor")
                },
                {
                    ("http://www.semanticweb.org/ispa/ontologies/2025/instance-model-2/CustomPieceSoftSensor",
                    "http://www.semanticweb.org/ispa/ontologies/2025/instance-model-2/CustomPiece"),
                    new DummySensor("http://www.semanticweb.org/ispa/ontologies/2025/instance-model-2/CustomPiece",
                        "http://www.semanticweb.org/ispa/ontologies/2025/instance-model-2/CustomPieceSoftSensor")
                },
                {
                    ("http://www.semanticweb.org/ispa/ontologies/2025/instance-model-2/TemperatureSensor1",
                    "http://www.semanticweb.org/ispa/ontologies/2025/instance-model-2/TemperatureSensor1Procedure"),
                    new TemperatureSensor("http://www.semanticweb.org/ispa/ontologies/2025/instance-model-2/TemperatureSensor1Procedure",
                        "http://www.semanticweb.org/ispa/ontologies/2025/instance-model-2/TemperatureSensor1",
                        _dummyRoomM370)
                },
                {
                    ("http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#EnergyConsumptionMeter",
                    "http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#EnergyConsumptionMeterProcedure"),
                    new EnergyConsumptionSensor("http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#EnergyConsumptionMeterProcedure",
                        "http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#EnergyConsumptionMeter",
                        _dummyRoomM370)
                },
                {
                    ("http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#TimeInRangeMeter",
                    "http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#TimeInRangeProcedure"),
                    new TimeInRangeSensor("http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#TimeInRangeProcedure",
                        "http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#TimeInRangeMeter",
                        _dummyRoomM370)
                },
                {
                    ("http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#EnergyConsumptionAccumulator",
                    "http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#EnergyConsumptionAccumulatorProcedure"),
                    new EnergyConsumptionAccumulatorSensor("http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#EnergyConsumptionAccumulatorProcedure",
                        "http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#EnergyConsumptionAccumulator",
                        _dummyRoomM370)
                },
                {
                    ("http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#TimeInRangeAccumulator",
                    "http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#TimeInRangeAccumulatedProcedure"),
                    new TimeInRangeAccumulatorSensor("http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#TimeInRangeAccumulatedProcedure",
                        "http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#TimeInRangeAccumulator",
                        _dummyRoomM370)
                },
                {
                    ("http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#PricePerEnergyAccumulator",
                    "http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#PricePerEnergyAccumulatorProcedure"),
                    new PricePerEnergyAccumulatorSensor("http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#PricePerEnergyAccumulatorProcedure",
                        "http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#PricePerEnergyAccumulator",
                        _dummyRoomM370)
                },
                {
                    ("http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#HumiditySensor",
                    "http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#HumiditySensorProcedure"),
                    new HumiditySensor("http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#HumiditySensorProcedure",
                        "http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#HumiditySensor",
                        _dummyRoomM370)
                },
                { // [VS] Abuse:
                    ("http://www.semanticweb.org/vs/ontologies/2025/11/untitled-ontology-97#DummySensor",
                    "http://www.semanticweb.org/vs/ontologies/2025/11/untitled-ontology-97#DummyProcedure"),
                    new ConstantSensor("http://www.semanticweb.org/vs/ontologies/2025/11/untitled-ontology-97#DummyProcedure",
                        "http://www.semanticweb.org/vs/ontologies/2025/11/untitled-ontology-97#DummySensor", -1)
                },
                {
                    ("http://www.semanticweb.org/ispa/ontologies/2025/instance-model-2/CompressionRatioSoftSensor",
                    "http://www.semanticweb.org/ispa/ontologies/2025/instance-model-2/CompressionRatioAlgorithm"),
                    new CompressionRatioSoftSensor("http://www.semanticweb.org/ispa/ontologies/2025/instance-model-2/CompressionRatioSoftSensor",
                        "http://www.semanticweb.org/ispa/ontologies/2025/instance-model-2/CompressionRatioAlgorithm")
                },
                {
                    ("http://www.semanticweb.org/ispa/ontologies/2025/instance-model-2/CustomPieceSoftSensor",
                    "http://www.semanticweb.org/ispa/ontologies/2025/instance-model-2/CustomPieceAlgorithm"),
                    new CustomPieceSoftSensor("http://www.semanticweb.org/ispa/ontologies/2025/instance-model-2/CustomPieceSoftSensor",
                        "http://www.semanticweb.org/ispa/ontologies/2025/instance-model-2/CustomPieceAlgorithm")
                },
                {
                    ("http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#MotionSensor",
                    "http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#MotionSensorProcedure"),
                    new MotionSensor("http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#MotionSensor",
                        "http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#MotionSensorProcedure")
                },
                {
                    ("http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#Fakepool",
                    "http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#FakepoolProcedure"),
                    new FakepoolSensor("http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#Fakepool",
                        "http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#FakepoolProcedure",
                        _factoryConfiguration.RoomM370Snapshot)
                },
                { // [VS] Forked model-hack
                    ("http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#PriceSensor",
                    "http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#PriceProcedure"),
                    new FakepoolSensor("http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#PriceSensor",
                        "http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#PriceProcedure",
                        _factoryConfiguration.RoomM370Snapshot)

                },
                {
                    ("http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#PriceDummySensor",
                    "http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#PriceDummyProcedure"),
                    new ConstantSensor("http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#PriceDummySensor",
                        "http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#PriceDummyProcedure", 1.58) // XXX In the absence of an FP-not-so-softsensor

                },
                {
                    ("http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#PricePerEnergySensor",
                    "http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#PricePerEnergyProcedure"),
                    new PricePerEnergySoftSensor("http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#PricePerEnergySensor",
                        "http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#PricePerEnergyProcedure", (x,y) => x*y)
                },



                // The following are workarounds due to a bug in how we query Inputs/Outputs and build soft sensor trees!
                {
                    ("http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#FakepoolNotFoundSensor",
                    "http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#FakepoolNotFoundProcedure"),
                    new GeneralConstantSensor("http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#FakepoolNotFoundSensor",
                        "http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#FakepoolNotFoundProcedure",
                        false)
                },
                {
                    ("http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#FakepoolStepSensor",
                    "http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#FakepoolStepProcedure"),
                    new GeneralConstantSensor("http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#FakepoolStepSensor",
                        "http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#FakepoolStepProcedure",
                        0.0)
                },
                {
                    ("http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#MapekCycleSensor",
                    "http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#MapekCycleProcedure"),
                    new GeneralConstantSensor("http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#MapekCycleSensor",
                        "http://www.semanticweb.org/ivans/ontologies/2025/instance-model-1#MapekCycleProcedure",
                        0)
                }
            };
        }
    }
}

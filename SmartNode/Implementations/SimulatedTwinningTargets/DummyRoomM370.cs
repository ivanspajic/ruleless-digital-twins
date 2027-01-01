using Femyou;
using Logic.Models.MapekModels;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;
using System.Diagnostics;
using VDS.RDF.Query.Optimisation;
using static Femyou.IModel;

namespace Implementations.SimulatedTwinningTargets
{
    public class DummyRoomM370 {
        private const string FmuModelName = "roomM370.fmu";
        private const string FmuInstanceName = "DummyRoomM370";
        private const string RoomTemperatureParameterName = "RoomTemperature";
        private const string RoomHumidityParameterName = "RoomHumidity";
        private const string EnergyConsumptionParameterName = "EnergyConsumption";
        private const string HeaterParameterName = "Heater";
        private const string FloorHeatingParameterName = "FloorHeating";
        private const string DehumidifierParameterName = "Dehumidifier";
        private const string TimeInRangeParameterName = "TimeInRange";
        private const int CycleDurationSeconds = 900;
        private const int SimulationFidelitySeconds = 100;
        
        private readonly Stopwatch _stopwatch = Stopwatch.StartNew();
        private readonly string _fmuModelFullFilepath;
        private readonly Random _randomGenerator;

        private double _roomTemperature = 17.7;
        private double _roomHumidity = 10.2;
        private double _energyConsumption = 0.0;
        private double _energyConsumptionAccumulated = 0.0;
        private double _pricePerEnergyAccumulated = 0.0;
        private double _timeInRange = 0.0;
        private double _timeInRangeAccumulated = 0.0;

        private int _heaterState = 0;
        private int _floorHeatingState = 0;
        private int _dehumidifierState = 0;
        private int _oldHeaterState = 0;
        private int _oldFloorHeatingState = 0;
        private int _oldDehumidifierState = 0;

        private bool _heaterStateUpdated = false;
        private bool _floorHeatingStateUpdated = false;
        private bool _dehumidifierStateUpdated = false;

        private IModel? _fmuModel;
        private IInstance? _fmuInstance;

        public DummyRoomM370(IServiceProvider serviceProvider, int seed){
            _fmuModelFullFilepath = Path.GetFullPath(Path.Combine(serviceProvider.GetRequiredService<FilepathArguments>().FmuDirectory, FmuModelName));
            _randomGenerator = new(seed);
        }

        // Used for Sensor access.
        public double RoomTemperature {
            get => _roomTemperature;
        }

        public double RoomHumidity {
            get => _roomHumidity;
        }

        public double EnergyConsumption {
            get => _energyConsumption;
        }

        public double TimeInRange {
            get => _timeInRange;
        }

        public double TimeInRangeAccumulated {
            get => _timeInRangeAccumulated;
            set => _timeInRangeAccumulated = value;
        }

        public double EnergyConsumptionAccumulated {
            get => _energyConsumptionAccumulated;
        }

        public double PricePerEnergyAccumulated {
            get => _pricePerEnergyAccumulated;
            set => _pricePerEnergyAccumulated = value;
        }

        // Used for Actuator access.
        public int HeaterState {
            set {
                _heaterState = value;
                _heaterStateUpdated = true;

                CheckAllActuatorsUpdated();
            }
        }

        public int FloorHeatingState {
            set {
                _floorHeatingState = value;
                _floorHeatingStateUpdated = true;

                CheckAllActuatorsUpdated();
            }
        }

        public int DehumidifierState {
            set {
                _dehumidifierState = value;
                _dehumidifierStateUpdated = true;

                CheckAllActuatorsUpdated();
            }
        }

        private void CheckAllActuatorsUpdated() {
            // Once all actuator states are updated, simulate the dummy environment.
            if (_heaterStateUpdated && _floorHeatingStateUpdated && _dehumidifierStateUpdated) {
                // Stop measuring the elapsed MAPE-K cycle time and pass it into the simulating method.
                _stopwatch.Stop();
                ExecuteFmu(_stopwatch.ElapsedMilliseconds / 1000.0);

                // Reset flags.
                _heaterStateUpdated = false;
                _floorHeatingStateUpdated = false;
                _dehumidifierStateUpdated = false;

                // Start measuring again.
                _stopwatch.Reset();
                _stopwatch.Start();
            }
        }

        private void ExecuteFmu(double mapekExecutionDuration) {
            // Check if we already loaded the model.
            _fmuModel ??= Model.Load(_fmuModelFullFilepath, new Collection<UnsupportedFunctions>([UnsupportedFunctions.SetTime2]));

            // Check if we already loaded the instance.
            _fmuInstance ??= _fmuModel.CreateCoSimulationInstance(FmuInstanceName);
            _fmuInstance.Reset();

            var roomTemperature = _fmuModel.Variables[RoomTemperatureParameterName];
            var roomHumidity = _fmuModel.Variables[RoomHumidityParameterName];
            var energyConsumption = _fmuModel.Variables[EnergyConsumptionParameterName];
            var timeInRange = _fmuModel.Variables[TimeInRangeParameterName];
            var heaterParameter = _fmuModel.Variables[HeaterParameterName];
            var floorHeatingParameter = _fmuModel.Variables[FloorHeatingParameterName];
            var dehumidifierParameter = _fmuModel.Variables[DehumidifierParameterName];

            // Set the old actuator states to account for TT changes during MAPE-K cycle execution before the DT enacted its decision.
            _fmuInstance.StartTime(0, (i) => {
                _fmuInstance.WriteInteger((heaterParameter, _oldHeaterState));
                _fmuInstance.WriteInteger((floorHeatingParameter, _oldFloorHeatingState));
                _fmuInstance.WriteInteger((dehumidifierParameter, _oldDehumidifierState));
                _fmuInstance.WriteReal((roomTemperature, _roomTemperature));
                _fmuInstance.WriteReal((roomHumidity, _roomHumidity));

                return true;
            });

            // Advance time for the duration of the MAPE-K execution to simulate TT changes in the meantime.
            AdvanceFmuTimeInSteps(_fmuInstance, mapekExecutionDuration);

            // Set the new actuator states.
            _fmuInstance.WriteInteger((heaterParameter, _heaterState));
            _fmuInstance.WriteInteger((floorHeatingParameter, _floorHeatingState));
            _fmuInstance.WriteInteger((dehumidifierParameter, _dehumidifierState));

            // Keep the actuator states for the next cycle.
            _oldHeaterState = _heaterState;
            _oldFloorHeatingState = _floorHeatingState;
            _oldDehumidifierState = _dehumidifierState;

            // Advance time for the remainder of the cycle after MAPE-K execution.
            var cycleDurationDelta = CycleDurationSeconds - mapekExecutionDuration;
            AdvanceFmuTimeInSteps(_fmuInstance, cycleDurationDelta);

            // Assign outputs to getters.
            var roomTemperatureOutput = _fmuInstance.ReadReal(roomTemperature).ToArray()[0];
            var roomHumidityOutput = _fmuInstance.ReadReal(roomHumidity).ToArray()[0];
            var energyConsumptionOutput = _fmuInstance.ReadReal(energyConsumption).ToArray()[0];
            var timeInRangeOutput = _fmuInstance.ReadReal(timeInRange).ToArray()[0];

            // Randomize the values to simulate a "real" environment. The randomization is seeded, so running this simulation with the same starting values
            // should produce deterministic outputs.
            var roomTemperatureDeviation = _randomGenerator.NextDouble() - 0.5;
            var roomHumidityDeviation = _randomGenerator.NextDouble() - 0.5;

            // Set the output properties for the next cycle.
            _roomTemperature = roomTemperatureOutput + roomTemperatureDeviation;
            _roomHumidity = roomHumidityOutput + roomHumidityDeviation;
            // Set this for soft sensors depending on the calculation.
            _energyConsumption = energyConsumptionOutput;
            _timeInRange = timeInRangeOutput;
            // Accumulate this for experimental data gathering.
            _energyConsumptionAccumulated = _energyConsumptionAccumulated + _energyConsumption;
            _timeInRangeAccumulated = _timeInRangeAccumulated + _timeInRange;
            
            // PURRRRRRRRRRRGEEEEEE!!!
            _fmuInstance.Dispose();
            _fmuInstance = null;
            _fmuModel.Dispose();
            _fmuModel = null;
        }

        private static void AdvanceFmuTimeInSteps(IInstance fmuInstance, double mapekExecutionDuration) {
            if (mapekExecutionDuration >= 0) {
                if (mapekExecutionDuration >= SimulationFidelitySeconds) {
                    var maximumSteps = (double)mapekExecutionDuration / SimulationFidelitySeconds;
                    var maximumStepsRoundedDown = (int)Math.Floor(maximumSteps);
                    var difference = maximumSteps - maximumStepsRoundedDown;

                    for (var i = 0; i < maximumStepsRoundedDown; i++) {
                        fmuInstance.AdvanceTime(SimulationFidelitySeconds);
                    }

                    // Advance the remainder of time to stay true to the simulation duration.
                    fmuInstance.AdvanceTime(difference);
                } else {
                    fmuInstance.AdvanceTime(mapekExecutionDuration);
                }
            } else {
                // XXX Review, might prevent FMU cleanup/reinitialisation?
                throw new Exception($"MAPE execution took longer than the alloted time ({CycleDurationSeconds}s)!");
            }
        }
    }
}

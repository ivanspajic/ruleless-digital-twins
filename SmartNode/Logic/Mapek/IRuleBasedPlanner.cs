using Logic.Models.MapekModels;

namespace Logic.Mapek {
    public interface IRuleBasedPlanner {
        public Simulation Plan(Cache cache);
    }
}

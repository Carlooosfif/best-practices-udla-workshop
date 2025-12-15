using Best_Practices.ModelBuilders;
using Best_Practices.Models;

namespace Best_Practices.Infraestructure.Factories
{
    public class FordExplorerCreator : VehicleTemplateCreator
    {
        protected override Vehicle BuildBaseVehicle()
        {
            var builder = new CarBuilder();
            return builder
                .SetModel("Explorer")
                .SetColor("Black")
                .Build();
        }

        protected override void ApplyModelSpecific(Vehicle vehicle)
        {
            // Si luego hay reglas específicas para Explorer, van aquí.
        }
    }
}

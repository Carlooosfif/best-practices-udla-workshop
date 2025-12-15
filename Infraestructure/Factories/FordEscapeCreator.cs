using Best_Practices.ModelBuilders;
using Best_Practices.Models;

namespace Best_Practices.Infraestructure.Factories
{
    public class FordEscapeCreator : VehicleTemplateCreator
    {
        protected override Vehicle BuildBaseVehicle()
        {
            var builder = new CarBuilder();
            return builder
                .SetBrand("Ford")
                .SetModel("Escape")
                .SetColor("Red")
                .Build();
        }

        protected override void ApplyModelSpecific(Vehicle vehicle)
        {
            // Reglas específicas de Escape (si aparecen luego) van aquí.
        }
    }
}

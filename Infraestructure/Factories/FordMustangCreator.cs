using Best_Practices.ModelBuilders;
using Best_Practices.Models;

namespace Best_Practices.Infraestructure.Factories
{
    public class FordMustangCreator : VehicleTemplateCreator
    {
        protected override Vehicle BuildBaseVehicle()
        {
            var builder = new CarBuilder();
            // CarBuilder por defecto ya trae Ford/Mustang/Red :contentReference[oaicite:7]{index=7}
            return builder.Build();
        }

        protected override void ApplyModelSpecific(Vehicle vehicle)
        {
            // Si luego hay reglas específicas para Mustang, van aquí.
        }
    }
}

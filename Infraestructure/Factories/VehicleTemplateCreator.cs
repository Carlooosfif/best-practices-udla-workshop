using Best_Practices.Models;
using System;

namespace Best_Practices.Infraestructure.Factories
{
    /// <summary>
    /// Template Method:
    /// Define el algoritmo de creación de un vehículo con pasos comunes (defaults)
    /// y pasos variables (modelo específico).
    /// </summary>
    public abstract class VehicleTemplateCreator : Creator
    {
        public override Vehicle Create()
        {
            var vehicle = BuildBaseVehicle(); // Paso variable
            ApplyDefaults(vehicle);           // Paso común
            ApplyModelSpecific(vehicle);      // Paso variable
            return vehicle;
        }

        /// <summary>
        /// Crea el vehículo base (marca, modelo, color, etc.)
        /// </summary>
        protected abstract Vehicle BuildBaseVehicle();

        /// <summary>
        /// Defaults solicitados: año actual + 20 propiedades por defecto.
        /// En el siguiente sprint solo tocas este método, no controladores ni factories.
        /// </summary>
        protected virtual void ApplyDefaults(Vehicle vehicle)
        {
            vehicle.Year = DateTime.Now.Year;

            // 20 propiedades por defecto (placeholders)
            for (int i = 1; i <= 20; i++)
            {
                vehicle.Attributes[$"Prop{i}"] = $"Default{i}";
            }
        }

        /// <summary>
        /// Reglas específicas del modelo (si aplica).
        /// </summary>
        protected abstract void ApplyModelSpecific(Vehicle vehicle);
    }
}

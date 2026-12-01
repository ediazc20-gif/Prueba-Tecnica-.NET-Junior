using GestionVentasApp.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionVentasApp.Data
{
    // Datos de ejemplo para poder probar la consulta jerárquica sin captura manual.
    public static class DbSeeder
    {
        public static void Seed(TestDbContext context)
        {
            context.Database.Migrate();

            if (context.Asesores.Any())
                return;

            var jefe1 = new Asesor { CodigoUnico = "J001", Nombre = "Marta Reyes", Nivel = NivelAsesor.JefeDeGrupo };
            var jefe2 = new Asesor { CodigoUnico = "J002", Nombre = "Carlos Pineda", Nivel = NivelAsesor.JefeDeGrupo };
            context.Asesores.AddRange(jefe1, jefe2);
            context.SaveChanges();

            var asesor1 = new Asesor { CodigoUnico = "A001", Nombre = "Luis Gómez", Nivel = NivelAsesor.AsesorNormal, JefeInmediatoId = jefe1.Id };
            var asesor2 = new Asesor { CodigoUnico = "A002", Nombre = "Ana Morales", Nivel = NivelAsesor.AsesorNormal, JefeInmediatoId = jefe1.Id };
            var asesor3 = new Asesor { CodigoUnico = "A003", Nombre = "Jorge Pérez", Nivel = NivelAsesor.AsesorNormal, JefeInmediatoId = jefe2.Id };
            context.Asesores.AddRange(asesor1, asesor2, asesor3);
            context.SaveChanges();

            context.Clientes.AddRange(
                new Cliente { CodigoUnico = "C001", Nombre = "Ferretería El Sol", Direccion = "5a Av. 10-20, Zona 1", Telefono = "22334455", Email = "contacto@elsol.com", AsesorId = asesor1.Id },
                new Cliente { CodigoUnico = "C002", Nombre = "Distribuidora Maya", Direccion = "12 Calle 4-56, Zona 4", Telefono = "22556677", Email = "ventas@distmaya.com", AsesorId = asesor1.Id },
                new Cliente { CodigoUnico = "C003", Nombre = "Comercial Las Américas", Direccion = "Blvd. Las Américas 3-21", Telefono = "23456789", Email = "info@lasamericas.com", AsesorId = asesor2.Id },
                new Cliente { CodigoUnico = "C004", Nombre = "Super Repuestos GT", Direccion = "Ruta 6, 8-10, Zona 9", Telefono = "24567890", Email = "compras@superrepuestos.com", AsesorId = asesor3.Id }
            );
            context.SaveChanges();
        }
    }
}

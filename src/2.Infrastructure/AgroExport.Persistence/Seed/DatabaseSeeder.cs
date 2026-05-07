using AgroExport.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace AgroExport.Persistence.Seed
{
    public static class DatabaseSeeder
    {
        public static async Task SeedRolesAndUsersAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<Role>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<User>>();
            var context = serviceProvider.GetRequiredService<AgroExport.Persistence.Context.ApplicationDbContext>();

            string[] roles = new[]
            {
                "Administrador del Sistema",
                "Gerente",
                "Supervisor de Laboratorio",
                "Supervisor de Campo",
                "Supervisor de Vivero",
                "Contador General"
            };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new Role { Name = role, Activo = true, Descripcion = role });
                }
            }

            var usersToCreate = new List<(string userName, string email, string role, string nombres, string apellidos, string dni)>
            {
                ("admin", "admin@agroexport.com", "Administrador del Sistema", "Admin", "Faichin", "11111111"),
                ("gerente", "gerente@agroexport.com", "Gerente", "Gerardo", "García", "33333333"),
                ("super_lab", "lab@agroexport.com", "Supervisor de Laboratorio", "Lucas", "Lab", "44444444"),
                ("super_campo", "campo@agroexport.com", "Supervisor de Campo", "Carlos", "Campo", "55555555"),
                ("super_vivero", "vivero@agroexport.com", "Supervisor de Vivero", "Vicente", "Vivero", "66666666"),
                ("contador", "contador@agroexport.com", "Contador General", "Celia", "Contable", "77777777")
            };

            foreach (var u in usersToCreate)
            {
                var user = await userManager.FindByEmailAsync(u.email);
                if (user == null)
                {
                    user = new User
                    {
                        UserName = u.userName,
                        Email = u.email,
                        Activo = true,
                        EmailConfirmed = true
                    };

                    var result = await userManager.CreateAsync(user, "Admin123$");
                    if (result.Succeeded)
                    {
                        await userManager.AddToRoleAsync(user, u.role);
                    }
                }
                else
                {
                    // Asegurar que la contraseña sea la estándar para desarrollo
                    user.EmailConfirmed = true;
                    await userManager.UpdateAsync(user);
                    await userManager.RemovePasswordAsync(user);
                    await userManager.AddPasswordAsync(user, "Admin123$");

                    // ASEGURAR ROL: Remover roles previos y asignar el actual para que los cambios en el seeder surtan efecto
                    var currentRoles = await userManager.GetRolesAsync(user);
                    if (!currentRoles.Contains(u.role))
                    {
                        await userManager.RemoveFromRolesAsync(user, currentRoles);
                        await userManager.AddToRoleAsync(user, u.role);
                    }
                }

                // Asegurar que exista el Trabajador
                var trabajadorExiste = context.Trabajadores.Any(t => t.UserId == user.Id);
                if (!trabajadorExiste)
                {
                    var areaNombre = u.role.Contains("Laboratorio") ? "Laboratorio" : 
                                    u.role.Contains("Campo") ? "Campo" :
                                    u.role.Contains("Vivero") ? "Vivero" : "Administración";

                    var area = context.Areas.FirstOrDefault(a => a.Nombre == areaNombre);
                    if (area == null)
                    {
                        area = new Area { Nombre = areaNombre, Descripcion = $"Área de {areaNombre}", Activo = true };
                        context.Areas.Add(area);
                        await context.SaveChangesAsync();
                    }

                    var trabajador = new Trabajador
                    {
                        Nombres = u.nombres,
                        Apellidos = u.apellidos,
                        Dni = u.dni,
                        EmailPersonal = u.email,
                        Cargo = u.role,
                        AreaId = area.Id,
                        UserId = user.Id,
                        Activo = true
                    };
                    context.Trabajadores.Add(trabajador);
                    await context.SaveChangesAsync();
                }
            }
        }
    }
}

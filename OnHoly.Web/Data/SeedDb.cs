using OnHoly.Common.Entities;
using OnHoly.Common.Enums;
using OnHoly.Web.Data.Entities;
using OnHoly.Web.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OnHoly.Web.Data
{
    public class SeedDb
    {
        private readonly DataContext _context;
        private readonly IUserHelper _userHelper;

        public SeedDb(DataContext context, IUserHelper userHelper)
        {
            _context = context;
            _userHelper = userHelper;
        }

        public async Task SeedAsync()
        {
            await _context.Database.EnsureCreatedAsync();
            await CheckCampsAsync();
            await CheckProfessionAsync();
            await CheckRolesAsync();
            await CheckUserAsync("0001", "Admin", "ITM", "admin@yopmail.com", "300 111 0000", "Calle Luna Calle Sol", UserType.Admin);
            await CheckUserAsync("0002", "Member", "ITM", "memberonholy@yopmail.com", "300 222 0000", "Calle Luna Calle Sol", UserType.Member);
            await CheckUserAsync("0003", "Teacher", "ITM", "teacheronholy@yopmail.com", "300 333 0000", "Calle Luna Calle Sol", UserType.Teacher);


        }

        private async Task CheckRolesAsync()
        {
            await _userHelper.CheckRoleAsync(UserType.Admin.ToString());
            await _userHelper.CheckRoleAsync(UserType.Member.ToString());
            await _userHelper.CheckRoleAsync(UserType.Teacher.ToString());
        }
        private async Task<User> CheckUserAsync(
        string document,
        string firstName,
        string lastName,
        string email,
        string phone,
        string address,
        UserType userType)
        {
            User user = await _userHelper.GetUserAsync(email);
            if (user == null)
            {
                user = new User
                {
                    FirstName = firstName,
                    LastName = lastName,
                    Email = email,
                    UserName = email,
                    PhoneNumber = phone,
                    Address = address,
                    Document = document,
                    Church = _context.Churches.FirstOrDefault(),
                    Profession = _context.Professions.FirstOrDefault(),
                    UserType = userType
                };
                await _userHelper.AddUserAsync(user, "123456");
                await _userHelper.AddUserToRoleAsync(user, userType.ToString());

                string token = await _userHelper.GenerateEmailConfirmationTokenAsync(user);
                await _userHelper.ConfirmEmailAsync(user, token);

            }
            return user;
        }

        private async Task CheckProfessionAsync()
        {
            if (!_context.Professions.Any())
            {
                _context.Professions.Add(new Profession
                {
                    Name = "Profesor"
                });
                _context.Professions.Add(new Profession
                {
                    Name = "Carnicero"
                });
                _context.Professions.Add(new Profession
                {
                    Name = "Mecanico"
                });
                _context.Professions.Add(new Profession
                {
                    Name = "Doctor"
                });
                await _context.SaveChangesAsync();
            }
        }

        private async Task CheckCampsAsync()
        {
            if (!_context.Camps.Any())
            {
                _context.Camps.Add(new Camp
                {
                    Name = "Campo 1",
                    Districts = new List<District>
                    {
                        new District
                        {
                            Name = "Distrito 1",
                            Churches = new List<Church>
                            {
                                new Church { Name = "Iglesia 1" },
                                new Church { Name = "Iglesia 2" }
                            }
                        },
                        new District
                        {
                            Name = "Distrito 2",
                            Churches = new List<Church>
                            {
                                new Church { Name = "Iglesia 3" },
                                new Church { Name = "Iglesia 4" }
                            }
                        },
                        
                    }
                });
                _context.Camps.Add(new Camp
                {
                    Name = "Campo 2",
                    Districts = new List<District>
                    {
                        new District
                        {
                            Name = "Distrito 3",
                            Churches = new List<Church>
                            {
                                new Church { Name = "Iglesia 5" },
                                new Church { Name = "Iglesia 6" }
                            }
                        },
                        new District
                        {
                            Name = "Distrito 4",
                            Churches = new List<Church>
                            {
                                new Church { Name = "Iglesia 7" },
                                new Church { Name = "Iglesia 8" }
                            }
                        },

                    }
                });
                _context.Camps.Add(new Camp
                {
                    Name = "Campo 3",
                    Districts = new List<District>
                    {
                        new District
                        {
                            Name = "Distrito 5",
                            Churches = new List<Church>
                            {
                                new Church { Name = "Iglesia 9" },
                                new Church { Name = "Iglesia 10" }
                            }
                        },
                        new District
                        {
                            Name = "Distrito 6",
                            Churches = new List<Church>
                            {
                                new Church { Name = "Iglesia 11" },
                                new Church { Name = "Iglesia 12" }
                            }
                        },

                    }
                });
                await _context.SaveChangesAsync();
            }
        } 
    }

}

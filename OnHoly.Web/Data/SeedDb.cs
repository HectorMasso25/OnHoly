using OnHoly.Common.Enums;
using OnHoly.Common.Models;
using OnHoly.Common.Services;
using OnHoly.Web.Data.Entities;
using OnHoly.Web.Helpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace OnHoly.Web.Data
{
    public class SeedDb
    {
        private readonly DataContext _context;
        private readonly IUserHelper _userHelper;
        private readonly IApiService _apiService;
        private readonly IBlobHelper _blobHelper;
        private readonly Random _random;

        public SeedDb(DataContext context, IUserHelper userHelper, IApiService apiService, IBlobHelper blobHelper​)
        {
            _context = context;
            _userHelper = userHelper;
            _apiService = apiService;
            _blobHelper = blobHelper;
            _random = new Random();
        }

        public async Task SeedAsync()
        {
            await _context.Database.EnsureCreatedAsync();
            await CheckCampsAsync();
            await CheckProfessionAsync();
            await CheckRolesAsync();
            await CheckUsersAsync();


        }

        private async Task CheckRolesAsync()
        {
            await _userHelper.CheckRoleAsync(UserType.Admin.ToString());
            await _userHelper.CheckRoleAsync(UserType.Member.ToString());
            await _userHelper.CheckRoleAsync(UserType.Teacher.ToString());
        }
        private async Task CheckUsersAsync()
        {
            if (!_context.Users.Any()) 
            { 
                await CheckAdminsAsync(); 
                await CheckTeachersAsync();
                await CheckMembersAsync();

            }
        }
        private async Task CheckMembersAsync() 
        { 
            for (int i = 1; i <= 100; i++) 
            { 
                await CheckUserAsync($"100{i}", $"member{i}@yopmail.com", UserType.Member,0); 
            } 
        }
        private async Task CheckAdminsAsync() 
        { 
            await CheckUserAsync("1001", "admin1@yopmail.com", UserType.Admin,0); 
        }
        private async Task CheckTeachersAsync()
        {
            for (int i = 1; i <= 12; i++)
            {
                await CheckUserAsync($"200{i}", $"teacher{i}@yopmail.com", UserType.Teacher,i);
            }
        }

        private async Task<User> CheckUserAsync(string document, string email, UserType userType, int n)
        {
            RandomUsers randomUsers; 
            do 
            { 
                randomUsers = await _apiService.GetRandomUser("https://randomuser.me", "api"); 
            } 
            while (randomUsers == null); 
            Guid imageId = Guid.Empty; 
            RandomUser randomUser = randomUsers.Results.FirstOrDefault(); 
            string imageUrl = randomUser.Picture.Large.ToString().Substring(22); 
            Stream stream = await _apiService.GetPictureAsync("https://randomuser.me", imageUrl); 
            if (stream != null) 
            { 
                imageId = await _blobHelper.UploadBlobAsync(stream, "users"); 
            }
            int churchId;
            if (n == 0)
            {
                 churchId = _random.Next(1, _context.Churches.Count());
            }
            else
            {
                 churchId = n;
            }
            int professionId = _random.Next(1, _context.Professions.Count());
            User user = await _userHelper.GetUserAsync(email); 
            if (user == null)
            {
                user = new User
                {
                    FirstName = randomUser.Name.First,
                    LastName = randomUser.Name.Last,
                    Email = email,
                    UserName = email,
                    PhoneNumber = randomUser.Cell,
                    Address = $"{randomUser.Location.Street.Number},{randomUser.Location.Street.Name}",
                    Document = document,
                    UserType = userType,
                    Church = await _context.Churches.FindAsync(churchId),
                    Profession = await _context.Professions.FindAsync(professionId),
                    ImageId = imageId,
                    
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

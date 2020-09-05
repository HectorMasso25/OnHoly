using OnHoly.Common.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OnHoly.Web.Data
{
    public class SeedDb
    {
        private readonly DataContext _context;
        public SeedDb(DataContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            await _context.Database.EnsureCreatedAsync();
            await CheckCampsAsync();
            await CheckProfessionAsync();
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

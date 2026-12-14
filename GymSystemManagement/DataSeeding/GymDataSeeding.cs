using GymSystemManagement.Context;
using GymSystemManagement.Entities;
using System.Text.Json;

namespace GymSystemManagement.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedAsync (GymDbContext dbContext , string seedPath , CancellationToken ct)
        {
            if (! dbContext.Plan.Any()) {
                try
                {
                    // Load Data From Json File >> Table Db
                    var plans = LoadDataFromJsonFile<Plan>("PlanSeeding.json", seedPath);
                    dbContext.AddRange(plans);

                    await dbContext.SaveChangesAsync(ct);

                    // Load Data From Json
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
            
        }

        public static IEnumerable<T> LoadDataFromJsonFile<T>(string fileName , string folderPath)
        {
            //D:\Route Assginments\GymSystemManagement\GymSystemManagement\GymSystemManagement\DataSeeding\
            var filePath = Path.Combine(folderPath, fileName);
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("Seeding Failed");
            }

            var jsonData = File.ReadAllText(filePath);

            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };
            // convert from json to collection

          return JsonSerializer.Deserialize<IEnumerable<T>>(jsonData) ?? [];
        }
    }
}

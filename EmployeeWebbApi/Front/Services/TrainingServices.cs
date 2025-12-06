using BlazorApp2.Models;
using System.Net.Http.Json;

namespace BlazorApp2.Services
{
    public class TrainingServices : ITrainingServices
    {
        private readonly HttpClient _http;
        public TrainingServices(HttpClient http) { _http = http; }

        public async Task<Training> CreateTraining(Training t)
        {
            // Map to backend DTO format
            var createDto = new
            {
                Title = t.Title,
                Description = t.Description,
                StartDate = t.StartDate,
                EndDate = t.EndDate,
                Trainer = t.Trainer,
                Location = t.Location,
                Cost = t.Cost,
                MaxParticipants = t.MaxParticipants,
                ManagerUserId = t.ManagerUserId,
                DeliveryMethod = t.DeliveryMethod ?? "In-Person",
                Category = t.Category
            };

            var resp = await _http.PostAsJsonAsync("/api/Trainings", createDto);
            resp.EnsureSuccessStatusCode();
            var r = await resp.Content.ReadFromJsonAsync<Training>();
            return r ?? throw new Exception("Failed to deserialize created training");
        }

        public async Task<bool> UpdateTraining(int id, Training t)
        {
            try
            {
                var resp = await _http.PutAsJsonAsync($"/api/Trainings/{id}", t);
                if (!resp.IsSuccessStatusCode)
                {
                    var errorContent = await resp.Content.ReadAsStringAsync();
                    var errorMessage = string.IsNullOrWhiteSpace(errorContent)
                        ? $"Failed to update training #{id}. Status: {(int)resp.StatusCode} {resp.ReasonPhrase}"
                        : $"Failed to update training #{id}: {errorContent}";
                    throw new HttpRequestException(errorMessage);
                }
                return true;
            }
            catch (HttpRequestException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new HttpRequestException($"Error updating training #{id}: {ex.Message}", ex);
            }
        }

        public async Task<bool> DeleteTraining(int id)
        {
            try
            {
                var resp = await _http.DeleteAsync($"/api/Trainings/{id}");
                if (!resp.IsSuccessStatusCode)
                {
                    var errorContent = await resp.Content.ReadAsStringAsync();
                    var errorMessage = string.IsNullOrWhiteSpace(errorContent)
                        ? $"Failed to delete training #{id}. Status: {(int)resp.StatusCode} {resp.ReasonPhrase}"
                        : $"Failed to delete training #{id}: {errorContent}";
                    throw new HttpRequestException(errorMessage);
                }
                return true;
            }
            catch (HttpRequestException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new HttpRequestException($"Error deleting training #{id}: {ex.Message}", ex);
            }
        }

        public async Task<Training> GetTraining(int id)
        {
            var resp = await _http.GetFromJsonAsync<Training>(string.Format("/api/Trainings/{0}", id));
            if (resp == null) throw new Exception("Training not found");
            return resp;
        }

        public async Task<List<Training>> GetTrainings()
        {
            var list = await _http.GetFromJsonAsync<List<Training>>("/api/Trainings");
            return list ?? new List<Training>();
        }

        public async Task<(bool success, string? message, string? code)> RegisterParticipant(int trainingId, int employeeId)
        {
            try
            {
                var resp = await _http.PostAsJsonAsync($"/api/Trainings/{trainingId}/register", employeeId);
                
                if (resp.IsSuccessStatusCode)
                {
                    var result = await resp.Content.ReadFromJsonAsync<RegisterParticipantResult>();
                    return (true, result?.message ?? "Employee successfully registered for training", null);
                }
                else
                {
                    try
                    {
                        var errorObj = await resp.Content.ReadFromJsonAsync<ErrorResponse>();
                        return (false, errorObj?.message ?? "Failed to register employee", errorObj?.code);
                    }
                    catch
                    {
                        var statusCode = (int)resp.StatusCode;
                        var errorMessage = statusCode switch
                        {
                            404 => "Training or employee not found",
                            409 => "Employee already registered or training is full",
                            400 => "Invalid registration data",
                            _ => "Failed to register employee"
                        };
                        return (false, errorMessage, null);
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"Registration error: {ex.Message}", null);
            }
        }

        private class RegisterParticipantResult
        {
            public string? message { get; set; }
            public int? trainingId { get; set; }
            public int? employeeId { get; set; }
        }

        public async Task<List<TrainingParticipantDTO>> GetTrainingParticipants(int trainingId)
        {
            try
            {
                var list = await _http.GetFromJsonAsync<List<TrainingParticipantDTO>>($"/api/Trainings/{trainingId}/participants");
                return list ?? new List<TrainingParticipantDTO>();
            }
            catch (Exception ex)
            {
                throw new HttpRequestException($"Error retrieving participants: {ex.Message}", ex);
            }
        }

        public async Task<bool> AddTrainingParticipant(int trainingId, int employeeId)
        {
            try
            {
                var resp = await _http.PostAsJsonAsync($"/api/Trainings/{trainingId}/participants/{employeeId}", new { });
                resp.EnsureSuccessStatusCode();
                return true;
            }
            catch (Exception ex)
            {
                throw new HttpRequestException($"Error adding participant to training: {ex.Message}", ex);
            }
        }

        public async Task<bool> RemoveTrainingParticipant(int trainingId, int employeeId)
        {
            try
            {
                var resp = await _http.DeleteAsync($"/api/Trainings/{trainingId}/participants/{employeeId}");
                resp.EnsureSuccessStatusCode();
                return true;
            }
            catch (Exception ex)
            {
                throw new HttpRequestException($"Error removing participant from training: {ex.Message}", ex);
            }
        }

        private class ErrorResponse
        {
            public string? message { get; set; }
            public string? code { get; set; }
        }
    }
}

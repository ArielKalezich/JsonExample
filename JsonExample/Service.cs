using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace JsonExample
{
    internal class Service
    {
        string baseUrl = "https://jsonplaceholder.typicode.com";
        private HttpClient _httpCilent;
        private readonly JsonSerializerOptions _jsonOptions;

        public Service()
        {
            _httpCilent = new HttpClient();
            _httpCilent.BaseAddress = new Uri(baseUrl);
            _jsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        }

        public async Task<List<Todo>> GetTodosAsync()
        {
            try
            {
                HttpResponseMessage response = await _httpCilent.GetAsync("/todos");

                if (response.IsSuccessStatusCode)
                {
                    string jsonString = await response.Content.ReadAsStringAsync();
                    List<Todo> todos = JsonSerializer.Deserialize<List<Todo>>(jsonString, _jsonOptions);
                    return todos;
                }
                else
                {
                    throw new Exception($"Error: {response.StatusCode}- {response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }


        }
        public async Task<List<User>> GetUsersAsync()
        {
            try
            {
                HttpResponseMessage response = await _httpCilent.GetAsync("/users");
                if (response.IsSuccessStatusCode)
                {
                    string jsonString = await response.Content.ReadAsStringAsync();
                    List<User> users = JsonSerializer.Deserialize<List<User>>(jsonString, _jsonOptions);
                    return users;
                }
                else
                {
                    throw new Exception($"Error: {(int)response.StatusCode}- {response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }
        public async Task<User> GetUserByIdAsync(int id)
        {
            try
            {
                HttpResponseMessage response = await _httpCilent.GetAsync($"/users/{id}");
                if (response.IsSuccessStatusCode)
                {
                    string jsonString = await response.Content.ReadAsStringAsync();
                    User user = JsonSerializer.Deserialize<User>(jsonString, _jsonOptions);
                    return user;
                }
                else
                {
                    if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    {
                        Console.WriteLine($"User with ID {id} not found.");
                        return null;
                    }
                    else
                    {
                        throw new Exception($"Error: {response.StatusCode}- {response.StatusCode}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }
        public async Task<bool> DeleteUserByIdAsync(int id)
        {
            try
            {
                HttpResponseMessage response = await _httpCilent.DeleteAsync($"/users/{id}");

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"User with ID {id} deleted successfully.");
                    return true;
                }

                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    Console.WriteLine($"User with ID {id} not found.");
                    return false;
                }

                throw new Exception($"Error: {response.StatusCode}- {response.StatusCode}");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }
    }
    }

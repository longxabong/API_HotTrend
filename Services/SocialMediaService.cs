using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using SocialMediaTrends.Models;
using System.Text.Json;

namespace SocialMediaTrends.Services
{
    public class SocialMediaService
    {
        private readonly HttpClient _http;

        public SocialMediaService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<HackerNewsTopic>> GetHackerNewsTrendingAsync()
        {
            var topIds = await _http.GetFromJsonAsync<List<int>>(
                "https://hacker-news.firebaseio.com/v0/topstories.json");

            // lấy hết, không cắt 10 nữa
            var tasks = topIds.Select(async id =>
            {
                var item = await _http.GetFromJsonAsync<HackerNewsTopic>(
                    $"https://hacker-news.firebaseio.com/v0/item/{id}.json",
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                return item;
            });

            return (await Task.WhenAll(tasks)).Where(t => t != null).ToList();
        }

        public async Task<List<HackerNewsComment>> GetCommentsAsync(HackerNewsTopic topic)
        {
            var comments = new List<HackerNewsComment>();
            if (topic.Kids == null) return comments;

            // chỉ lấy 5 comment đầu
            foreach (var kidId in topic.Kids.Take(5))
            {
                var c = await _http.GetFromJsonAsync<HackerNewsComment>($"https://hacker-news.firebaseio.com/v0/item/{kidId}.json");
                if (c != null && !string.IsNullOrEmpty(c.Text))
                    comments.Add(c);
            }
            return comments;
        }

    }
}

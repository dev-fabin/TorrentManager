using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Http;
using TorrentManager.Infra.QBitTorrent.Interfaces;
using TorrentManager.Infra.QBitTorrent.Models;

namespace TorrentManager.Infra.QBitTorrent.Clients
{
    public class QBitTorrentClient : IQBittorrentClient
    {
        private readonly HttpClient _http;
        private readonly string _username;
        private readonly string _password;
        public QBitTorrentClient(HttpClient http, IConfiguration configuration)
        {
            _http = http;
            _username = configuration["QBitTorrent:Username"];
            _password = configuration["QBitTorrent:Password"];
        }

        public async Task<TorrentResponse> AddMagnetAsync(string magnetLink)
        {
            await Auth();

            var content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("urls", magnetLink)
            });

            var response = await _http.PostAsync(
                "/api/v2/torrents/add",
                content);

            response.EnsureSuccessStatusCode();

            var torrentresponse = await GetDownloadingTorrentsAsync();

            return torrentresponse.FirstOrDefault();
        }

        public async Task DeleteTorrentAsync(string hash)
        {
            await Auth();

            var content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("hashes", hash),
                new KeyValuePair<string, string>("deleteFiles", "true")
            });
            var response = await _http.PostAsync(
                "/api/v2/torrents/delete",
                content);

            response.EnsureSuccessStatusCode();
        }

        private async Task Auth()
        {
            var content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("username", _username),
                new KeyValuePair<string, string>("password", _password)
            });

            var response = await _http.PostAsync(
                "/api/v2/auth/login",
                content);

            response.EnsureSuccessStatusCode();
        }

        public async Task<List<TorrentResponse>?> GetTorrentsAsync()
        {
            await Auth();

            var response = await _http.GetAsync("/api/v2/torrents/info");

            response.EnsureSuccessStatusCode();

            var torrents = await response.Content.ReadFromJsonAsync<List<TorrentResponse>>();

            return torrents;
        }

        public async Task<List<TorrentResponse>?> GetDownloadingTorrentsAsync()
        {
            await Auth();

            var response = await _http.GetAsync("/api/v2/torrents/info?filter=downloading&sort=added_on&reverse=false");

            response.EnsureSuccessStatusCode();

            var torrents = await response.Content.ReadFromJsonAsync<List<TorrentResponse>>();

            return torrents;
        }
    }
}

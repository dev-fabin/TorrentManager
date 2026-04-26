using MassTransit;
using System.Diagnostics;
using TorrentManager.Application.Interfaces;
using TorrentManager.Contracts.Messages;
using TorrentManager.Domain.Entities;
using TorrentManager.Domain.Repositories;
using TorrentManager.Infra.AMQP.Publishers;
using TorrentManager.Infra.QBitTorrent.Interfaces;
using TorrentManager.Infra.QBitTorrent.Models;
using TorrentManager.Infra.QBitTorrent.Utils;

namespace TorrentManager.Application.Services
{
    public class TorrentService : ITorrentService
    {
        private readonly IMessagePublisher _publisher;
        private readonly IQBittorrentClient _qBittorrentClient;
        private readonly ITorrentDownloadRepository _torrentDownloadRepository;

        public TorrentService(IMessagePublisher publisher, IQBittorrentClient qBittorrentClient, ITorrentDownloadRepository torrentDownloadRepository)
        {
            _publisher = publisher;
            _qBittorrentClient = qBittorrentClient;
            _torrentDownloadRepository = torrentDownloadRepository;
        }

        public async Task CheckProgressTorrents()
        {
            var torrents = _torrentDownloadRepository.GetProgressTorrents();

            foreach (var torrent in torrents)
            {
                // Aqui você pode implementar a lógica para verificar o status do torrent usando o _qBittorrentClient
                // e atualizar o status do torrent no banco de dados conforme necessário.

                var torrentList = await _qBittorrentClient.GetTorrentsAsync();

                var matchingTorrent = torrentList?.FirstOrDefault(t => t.Name == torrent.FileName);
                
                if (matchingTorrent != null)
                {
                    if (matchingTorrent.Size == matchingTorrent.Completed)
                    {
                        var sourcePath = torrent.SourcePath;
                        var destinyPath = torrent.DestinyPath;

                        // Aqui você pode implementar a lógica para mover o arquivo do sourcePath para o destinyPath
                        if (!Directory.Exists(sourcePath))
                            return;

                        await MoveTorrentDirectoryToDestiny(torrent, sourcePath, destinyPath);
                        await MoveTorrentFileToDestiny(torrent, sourcePath, destinyPath);

                        _qBittorrentClient.DeleteTorrentAsync(matchingTorrent.Hash);

                        torrent.Status = Domain.Enums.DownloadStatus.Completed;
                        _torrentDownloadRepository.Update(torrent);
                    }
                    else
                    {
                        torrent.Status = Domain.Enums.DownloadStatus.InProgress;
                        _torrentDownloadRepository.Update(torrent);
                    }
                }



            }
        }

        private async Task MoveTorrentFileToDestiny(TorrentDownload torrent, string sourcePath, string? destinyPath)
        {
            var files = Directory.GetFiles(sourcePath);

            var file = files.FirstOrDefault(d => Path.GetFileName(d) == torrent.FileName);

            var fileName = Path.GetFileName(file);
            var extension = Path.GetExtension(file);

            if (file != null && extension == ".mkv")
            {
                var destinyDirectory = Path.Combine(torrent.DestinyPath, torrent.PathName);

                Directory.CreateDirectory(destinyDirectory);

                if (!Directory.Exists(destinyDirectory))
                    return;

                File.Copy(file, destinyDirectory);
            }
        }

        private async Task MoveTorrentDirectoryToDestiny(TorrentDownload torrent, string sourcePath, string? destinyPath)
        {
            var directories = Directory.GetDirectories(sourcePath);

            var directorie = directories.FirstOrDefault(d => Path.GetFileName(d) == torrent.FileName);

            var destFile = Path.Combine(destinyPath, torrent.PathName);

            if (Directory.Exists(destFile))
            {
                Directory.Delete(destFile);
            }

            Directory.CreateDirectory(destFile);

            DirectoryInfo diSource = new DirectoryInfo(directorie);
            DirectoryInfo diTarget = new DirectoryInfo(destFile);
            DirectoryUtil.CopyAll(diSource, diTarget);
        }

        public async Task RequestDownload(string magnet, string pathName)
        {
            _torrentDownloadRepository.BeginTransaction();

            try
            {
                var torrent = new TorrentDownload(Guid.NewGuid(), magnet, pathName);

                _torrentDownloadRepository.Add(torrent);

                await _publisher.PublishAsync(
                    new RequestDownloadMessage(magnet));

                _torrentDownloadRepository.CommitTransaction();

            }
            catch (Exception)
            {
                _torrentDownloadRepository.RollbackTransaction();
                throw;
            }

        }

        public async Task StartDownload(string magnet)
        {
            _torrentDownloadRepository.BeginTransaction();

            try
            {
                var torrent = _torrentDownloadRepository.GetByMagnet(magnet);

                if (torrent == null)
                {
                    throw new Exception("Torrent not found");
                }

                var torrentReponse = await _qBittorrentClient.AddMagnetAsync(magnet);

                if (torrent != null)
                {
                    torrent.Status = Domain.Enums.DownloadStatus.Started;
                    torrent.FileName = torrentReponse.Name;

                    if (Debugger.IsAttached)
                    {
                        torrent.SourcePath = torrentReponse.Save_path;
                    }
                    else
                    {
                        torrent.SourcePath = "/app/downloads";
                    }

                    if (Debugger.IsAttached)
                    {
                        torrent.DestinyPath = @"C:\Users\Fabiano Rocha\filmes";
                    }
                    else
                    {
                        torrent.DestinyPath = "/app/filmes";
                    }

                    _torrentDownloadRepository.Update(torrent);
                }

                _torrentDownloadRepository.CommitTransaction();
            }
            catch (Exception ex)
            {
                _torrentDownloadRepository.RollbackTransaction();
                _torrentDownloadRepository.GetByMagnet(magnet)?.MarkAsFailed(ex.Message);
                throw;
            }

        }
    }
}

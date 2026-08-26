
using ATTSystems.QMS.Data;

using ATTSystems.QMS.Hubs;

using Microsoft.AspNetCore.SignalR;

using Microsoft.EntityFrameworkCore;

namespace ATTSystems.QMS.Services
    {
    public class QueueService
        {
        private readonly
            ApplicationDbContext _context;

        private readonly
            IHubContext<QueueHub> _hubContext;

        public QueueService(
            ApplicationDbContext context,
            IHubContext<QueueHub> hubContext)
            {
            _context = context;

            _hubContext = hubContext;
            }

        // =========================
        // UPDATE STATUS
        // =========================

                                    
public async Task MarkCritical(
    int tokenId)
            {
            var queue =
                await _context.QueueTokens
                    .FirstOrDefaultAsync(x =>
                        x.Id == tokenId);

            if (queue == null)
                {
                return;
                }

            queue.StatusId = 7;

            queue.CriticalMarkedTime =
                DateTime.Now;

            await _context.SaveChangesAsync();

            await _hubContext
                .Clients
                .All
                .SendAsync("QueueUpdated");
            }


public async Task CompleteReport(
    int tokenId)
            {
            var queue =
                await _context.QueueTokens
                    .FirstOrDefaultAsync(x =>
                        x.Id == tokenId);

            if (queue == null)
                {
                return;
                }

            queue.StatusId = 5;

            queue.ReportCompletedTime =
                DateTime.Now;

            await _context.SaveChangesAsync();

            await _hubContext
                .Clients
                .All
                .SendAsync("QueueUpdated");
            }

public async Task MoveToReporting(
    int tokenId)
            {
            var queue =
                await _context.QueueTokens
                    .FirstOrDefaultAsync(x =>
                        x.Id == tokenId);

            if (queue == null)
                {
                return;
                }

            queue.StatusId = 4;

            queue.ReportingStartTime =
                DateTime.Now;

            await _context.SaveChangesAsync();

            await _hubContext
                .Clients
                .All
                .SendAsync("QueueUpdated");
            }

public async Task StartScan(
    int tokenId)
            {
            var queue =
                await _context.QueueTokens
                    .FirstOrDefaultAsync(x =>
                        x.Id == tokenId);

            if (queue == null)
                {
                return;
                }

            queue.StatusId = 3;

            queue.ScanStartTime =
                DateTime.Now;

            await _context.SaveChangesAsync();

            await _hubContext
                .Clients
                .All
                .SendAsync("QueueUpdated");
            }

        }
    }

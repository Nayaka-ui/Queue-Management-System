// // ============================================================
// // DASHBOARD JS - Complete Dashboard Functionality
// // ============================================================

// // Global variables
// var dashboardChart = null;
// var refreshInterval = null;
// var REFRESH_INTERVAL_MS = 1000000; // 10 seconds

// // ============================================================
// // INITIALIZATION - Called when page loads
// // ============================================================
// $(document).ready(function () {
//     console.log('Dashboard initializing...');
    
//     // Load initial data
//     loadDashboardData();
    
//     // Start auto-refresh
//     startAutoRefresh();
// });

// // ============================================================
// // LOAD DASHBOARD DATA FROM CONTROLLER
// // ============================================================
// function loadDashboardData() {
//     showLoading();
    
//     $.ajax({
//         url: '/Home/GetDashboardData', // Your controller action
//         type: 'GET',
//         dataType: 'json',
//         success: function (response) {
//             if (response.success) {
//                 updateDashboard(response.data);
//                 updateChart(response.data.counterChartData);
//                 updateLastUpdated(response.data.generatedAt);
//                 hideLoading();
//             } else {
//                 showError('Failed to load dashboard data: ' + response.message);
//             }
//         },
//         error: function (xhr, status, error) {
//             console.error('AJAX Error:', error);
//             showError('Error loading dashboard data. Please refresh the page.');
//             hideLoading();
//         }
//     });
// }

// // ============================================================
// // REFRESH DASHBOARD (Manual refresh)
// // ============================================================
// function refreshDashboard() {
//     console.log('Manual refresh triggered...');
//     loadDashboardData();
// }

// // ============================================================
// // UPDATE DASHBOARD WITH NEW DATA
// // ============================================================
// function updateDashboard(data) {
//     if (!data) return;
    
//     // 1. Update Stats Cards
//     updateStats(data);
    
//     // 2. Update Token Distribution
//     updateTokenDistribution(data.tokenDistribution);
    
//     // 3. Update Counter Performance Summary
//     updateCounterPerformance(data.counterPerformance);
    
//     // 4. Update Service Performance
//     updateServicePerformance(data);
    
//     // 5. Update Quality Targets
//     updateQualityTargets(data.qualityTargets);
    
//     // 6. Update Token Trend
//     updateTokenTrend(data.tokenTrend);
    
//     // 7. Update Recent Alerts
//     updateRecentAlerts(data.recentAlerts);
    
//     // 8. Update Live Queue
//     updateLiveQueue(data.liveToken);
    
//     // 9. Update Last Updated Time
//     updateLastUpdated(data.generatedAt);
// }

// // ============================================================
// // UPDATE STATS CARDS
// // ============================================================
// function updateStats(data) {
//     $('#totalTokens').text(data.totalTokenIssued || 0);
//     $('#todayNewTokens').text(data.todayNewTokens || 0);
//     $('#waitingTokens').text(data.totalTokenWaiting || 0);
//     $('#servedTokens').text(data.totalTokenCalled || 0);
//     $('#inServiceCount').text(data.totalTokenInService || 0);
    
//     $('#completedCount').text(data.totalTokenCompleted || 0);
//     $('#escalatedCount').text(data.totalTokenCancelled || 0);
//     $('#skippedCount').text(data.totalTokenSkipped || 0);
//     $('#activeCounters').text(data.activeCounters || 0);
// }
// // ============================================================
// // UPDATE TOKEN DISTRIBUTION
// // ============================================================
// function updateTokenDistribution(distribution) {
//     if (!distribution || !distribution.length) return;    
//     var container = $('#tokenDistribution');
//     container.empty();    
//     var legendHtml = '';    
//     distribution.forEach(function(item) {
//         // Main items
//         container.append(
//             '<div class="dist-item">' +
//                 '<span class="label">' +
//                     '<span class="dot" style="background:' + item.colorHex + ';"></span>' +
//                     item.status +
//                 '</span>' +
//                 '<span class="val">' + item.count + ' <span class="pct">(' + item.percentage + '%)</span></span>' +
//             '</div>'
//         );        
//         // Legend items
//         legendHtml +=
//             '<span>' +
//                 '<i class="fas fa-circle" style="color:' + item.colorHex + ';font-size:9px;"></i> ' +
//                 item.status + ': ' + item.count +
//             '</span>';
//     });    
//     // Update legend
//     $('#distributionLegend').html(legendHtml);
// }
// // ============================================================
// // UPDATE COUNTER PERFORMANCE SUMMARY
// // ============================================================
// function updateCounterPerformance(counters) {
//     if (!counters || !counters.length) return;
    
//     var total = counters.reduce(function(sum, c) { return sum + c.tokensServed; }, 0);
//     var peak = counters.reduce(function(max, c) { return c.tokensServed > max.tokensServed ? c : max; }, counters[0]);
//     var low = counters.reduce(function(min, c) { return c.tokensServed < min.tokensServed ? c : min; }, counters[0]);
    
//     $('#counterTotal').text(total);
//     $('#counterPeak').text(peak.counterName + ' (' + peak.tokensServed + ')');
//     $('#counterLow').text(low.counterName + ' (' + low.tokensServed + ')');
// }
// // ============================================================
// // UPDATE SERVICE PERFORMANCE
// // ============================================================
// function updateServicePerformance(data) {

//     $('#serviceAvgTime').text(data.averageServiceTimeMinutes || 0);

//     $('#serviceLongestWait').text(data.longestWaitingMinutes || 0);

//     $('#serviceSLA').text(
//         (data.slaCompliancePercentage || 0) + '%'
//     );

//     $('#serviceEscalated').text(data.totalTokenSkipped || 0);

//     $('#serviceAbandoned').text(data.totalTokenCancelled || 0);
// }

// // ============================================================
// // UPDATE QUALITY TARGETS
// // ============================================================
// function updateQualityTargets(targets) {
//     if (!targets || !targets.length) return;
    
//     var container = $('#qualityTargets');
//     container.empty();
    
//     var metCount = 0;
    
//     targets.forEach(function(target) {
//         if (target.isMet) metCount++;
        
//         container.append(
//             '<div class="target-item">' +
//                 '<span class="label">' + target.name + '</span>' +
//                 '<span class="target-val">' +
//                     target.targetValue + 
//                     ' <span class="' + target.statusClass + '">' + target.statusIcon + '</span>' +
//                 '</span>' +
//             '</div>'
//         );
//     });
    
//     $('#qualitySummary').html(
//         '<span class="green">✓</span> on target &nbsp;·&nbsp; ' +
//         '<span class="red">✗</span> needs improvement &nbsp;·&nbsp; ' +
//         metCount + '/' + targets.length + ' met'
//     );
// }

// // ============================================================
// // UPDATE TOKEN TREND
// // ============================================================
// function updateTokenTrend(trend) {
//     if (!trend || !trend.length) return;
    
//     var container = $('#tokenTrend');
//     container.empty();
    
//     var legendHtml = '';
    
//     trend.forEach(function(item) {
//         container.append(
//             '<div class="dist-item">' +
//                 '<span class="label">' +
//                     '<span class="dot" style="background:' + item.colorHex + ';"></span>' +
//                     item.status +
//                 '</span>' +
//                 '<span class="val">' + item.count + ' <span class="pct">(' + item.percentage + '%)</span></span>' +
//             '</div>'
//         );
        
//         legendHtml +=
//             '<span>' +
//                 '<i class="fas fa-circle" style="color:' + item.colorHex + ';font-size:9px;"></i> ' +
//                 item.count +
//             '</span>';
//     });
    
//     $('#trendLegend').html(legendHtml);
// }

// // ============================================================
// // UPDATE RECENT ALERTS
// // ============================================================
// function updateRecentAlerts(alerts) {
//     if (!alerts) return;
    
//     var container = $('#recentAlerts');
//     container.empty();
    
//     var unreadCount = alerts.filter(function(a) { return !a.isRead; }).length;
//     $('#alertCount').text(unreadCount + ' new');
    
//     if (alerts.length === 0) {
//         container.append(
//             '<div style="text-align:center;padding:15px;color:#718096;">' +
//                 '<i class="fas fa-check-circle" style="color:#38a169;"></i> No alerts' +
//             '</div>'
//         );
//         return;
//     }
    
//     alerts.forEach(function(alert) {
//         container.append(
//             '<div class="alert-item ' + alert.severityClass + '">' +
//                 '<i class="fas ' + alert.icon + '" style="color:' + alert.iconColor + ';"></i>' +
//                 '<span><strong>' + alert.relatedEntity + '</strong> ' + alert.message + '</span>' +
//                 '<span class="time">' + alert.timeDisplay + '</span>' +
//             '</div>'
//         );
//     });
// }

// // ============================================================
// // UPDATE LIVE QUEUE TABLE
// // ============================================================
// function updateLiveQueue(tokens) {
//     if (!tokens) return;
    
//     var container = $('#liveQueueBody');
//     container.empty();
    
//     $('#queueCount').text(tokens.length + ' tokens');
    
//     if (tokens.length === 0) {
//         container.append(
//             '<tr>' +
//                 '<td colspan="6" style="text-align:center;padding:20px;color:#718096;">' +
//                     '<i class="fas fa-check-circle" style="color:#38a169;"></i> No tokens in queue' +
//                 '</td>' +
//             '</tr>'
//         );
//         return;
//     }
    
//     tokens.forEach(function(token) {
//         container.append(
//             '<tr>' +
//                 '<td><strong>' + (token.tokenNumber || 'N/A') + '</strong></td>' +
//                 '<td>' + (token.counterName || 'Unassigned') + '</td>' +
//                 '<td>' + (token.servicename || 'General') + '</td>' +
//                 '<td><span class="status-badge ' + (token.statusClass || 'waiting') + '">' + 
//                     (token.statusName || 'Waiting') + 
//                 '</span></td>' +
//                 '<td>' + (token.waitTimeDisplay || '—') + '</td>' +
//                 '<td>' + (token.queueDateDisplay || '—') + '</td>' +
//             '</tr>'
//         );
//     });
// }

// // ============================================================
// // UPDATE CHART
// // ============================================================
// function updateChart(chartData) {
//     if (!chartData) return;
    
//     var ctx = document.getElementById('counterChart').getContext('2d');
    
//     // Destroy existing chart if it exists
//     if (dashboardChart) {
//         dashboardChart.destroy();
//     }
    
//     // Create new chart
//     dashboardChart = new Chart(ctx, {
//         type: 'line',
//         data: {
//             labels: chartData.labels || ['9 AM', '10 AM', '11 AM', '12 PM', '1 PM', '2 PM', '3 PM', '4 PM'],
//             datasets: chartData.datasets || []
//         },
//         options: {
//             responsive: true,
//             maintainAspectRatio: false,
//             interaction: {
//                 mode: 'index',
//                 intersect: false,
//             },
//             plugins: {
//                 legend: {
//                     display: true,
//                     position: 'top',
//                     labels: {
//                         boxWidth: 12,
//                         padding: 10,
//                         font: { size: 10, weight: '600' },
//                         usePointStyle: true,
//                         pointStyle: 'circle',
//                         color: '#4a5568'
//                     }
//                 },
//                 tooltip: {
//                     backgroundColor: '#1a202c',
//                     titleColor: '#fff',
//                     bodyColor: '#e2e8f0',
//                     borderColor: '#2d3748',
//                     borderWidth: 1,
//                     padding: 10,
//                     cornerRadius: 6,
//                     callbacks: {
//                         label: function(context) {
//                             return context.dataset.label + ': ' + context.parsed.y + ' tokens';
//                         }
//                     }
//                 }
//             },
//             scales: {
//                 y: {
//                     beginAtZero: true,
//                     grid: {
//                         color: 'rgba(0, 0, 0, 0.05)',
//                     },
//                     ticks: {
//                         stepSize: 5,
//                         font: { size: 9 },
//                         color: '#718096'
//                     }
//                 },
//                 x: {
//                     grid: {
//                         display: false,
//                     },
//                     ticks: {
//                         font: { size: 9 },
//                         color: '#718096'
//                     }
//                 }
//             },
//             elements: {
//                 line: {
//                     borderWidth: 2,
//                 }
//             }
//         }
//     });
// }

// // ============================================================
// // UPDATE LAST UPDATED TIME
// // ============================================================
// function updateLastUpdated(timestamp) {
//     if (!timestamp) return;
    
//     var date = new Date(timestamp);
//     var timeString = date.toLocaleTimeString('en-US', { 
//         hour: '2-digit', 
//         minute: '2-digit', 
//         second: '2-digit',
//         hour12: true 
//     });
//     $('#lastUpdated').text(timeString);
// }

// // ============================================================
// // AUTO-REFRESH FUNCTIONS
// // ============================================================
// function startAutoRefresh() {
//     if (refreshInterval) {
//         clearInterval(refreshInterval);
//     }
//     refreshInterval = setInterval(function() {
//         console.log('Auto-refresh triggered...');
//         loadDashboardData();
//     }, REFRESH_INTERVAL_MS);
// }

// function stopAutoRefresh() {
//     if (refreshInterval) {
//         clearInterval(refreshInterval);
//         refreshInterval = null;
//     }
// }

// function toggleAutoRefresh() {
//     if (refreshInterval) {
//         stopAutoRefresh();
//         $('#refreshToggle').text('Start Auto-Refresh');
//     } else {
//         startAutoRefresh();
//         $('#refreshToggle').text('Stop Auto-Refresh');
//     }
// }

// // ============================================================
// // UI HELPERS
// // ============================================================
// function showLoading() {
//     // You can add a loading spinner overlay here
//     // For example: $('#loadingOverlay').show();
// }

// function hideLoading() {
//     // You can hide the loading spinner here
//     // For example: $('#loadingOverlay').hide();
// }

// function showError(message) {
//     // You can show an error toast/notification here
//     console.error(message);
//     // Example: $('#errorToast').text(message).show();
// }

// // ============================================================
// // EXPOSE FUNCTIONS GLOBALLY (for inline onclick usage)
// // ============================================================
// window.refreshDashboard = refreshDashboard;
// window.toggleAutoRefresh = toggleAutoRefresh;

// ============================================================
// DASHBOARD JS - Complete Dashboard Functionality
// ============================================================

var dashboardChart = null;
var refreshInterval = null;
var REFRESH_INTERVAL_MS = 5000;

// ============================================================
// INITIALIZATION
// ============================================================
$(document).ready(function () {
   
    loadDashboardData();
    startAutoRefresh();
});

// ============================================================
// LOAD DASHBOARD DATA
// ============================================================
function loadDashboardData() {
    showLoading();
    
    $.ajax({
        url: '/Home/GetDashboardData',
        type: 'GET',
        dataType: 'json',
        success: function (response) {
            if (response.success) {
                updateDashboard(response.data);
                updateChart(response.data.counterChartData);
                updateLastUpdated(response.data.generatedAt);
                hideLoading();
            } else {
                showError('Failed to load dashboard data: ' + response.message);
                hideLoading();
            }
        },
        error: function (xhr, status, error) {
            console.error('AJAX Error:', error);
            showError('Error loading dashboard data. Please refresh the page.');
            hideLoading();
        }
    });
}

// ============================================================
// REFRESH DASHBOARD
// ============================================================
function refreshDashboard() {
    console.log('Manual refresh triggered...');
    loadDashboardData();
}

// ============================================================
// UPDATE DASHBOARD
// ============================================================
function updateDashboard(data) {
    if (!data) return;
    
    updateStats(data);
    updateTokenDistribution(data.tokenDistribution);
    updateCounterPerformance(data.counterPerformance);
    updateServicePerformance(data);
    updateQualityTargets(data.qualityTargets);
    updateTokenTrend(data.tokenTrend);
    updateDepartmentPerformance(data.departmentPerformance);
    updateRecentAlerts(data.recentAlerts);
    updateLiveQueue(data.liveToken);
    updateQueueLegend(data.liveTokens);
}

// ============================================================
// UPDATE STATS CARDS (8 cards)
// ============================================================
function updateStats(data) {
    if (!data) return;
    
    $('#totalTokens').text(data.totalTokensIssued || 0);
    $('#todayNewTokens').text(data.todayNewTokens || 0);
    
    $('#waitingTokens').text(data.tokensWaiting || 0);
    $('#avgWaitTime').text(data.averageWaitTimeMinutes || 0);
    
    $('#calledTokens').text(data.tokensCalled || 0);
    $('#calledPercentage').text(data.calledPercentage || 0);
    
    $('#scanningTokens').text(data.tokensScanning || 0);
    $('#scanningPercentage').text(data.scanningPercentage || 0);
    
    $('#reportingTokens').text(data.tokensReporting || 0);
    $('#reportingPercentage').text(data.reportingPercentage || 0);
    
    $('#completedTokens').text(data.tokensCompleted || 0);
    $('#completedPercentage').text(data.completedPercentage || 0);
    
    $('#skippedTokens').text(data.tokensSkipped || 0);
    $('#skippedPercentage').text(data.skippedPercentage || 0);
    
    $('#criticalTokens').text(data.tokensCritical || 0);
    $('#criticalPercentage').text(data.criticalPercentage || 0);
}

// ============================================================
// UPDATE TOKEN DISTRIBUTION
// ============================================================
function updateTokenDistribution(distribution) {
    if (!distribution || !distribution.length) return;
    
    var container = $('#tokenDistribution');
    container.empty();
    var legendHtml = '';
    
    distribution.forEach(function(item) {
        container.append(
            '<div class="dist-item">' +
                '<span class="label">' +
                    '<span class="dot" style="background:' + item.colorHex + ';"></span>' +
                    item.status +
                '</span>' +
                '<span class="val">' + item.count + ' <span class="pct">(' + item.percentage + '%)</span></span>' +
            '</div>'
        );
        
        legendHtml +=
            '<span>' +
                '<i class="fas fa-circle" style="color:' + item.colorHex + ';font-size:9px;"></i> ' +
                item.status + ': ' + item.count +
            '</span>';
    });
    
    $('#distributionLegend').html(legendHtml);
}

// ============================================================
// UPDATE COUNTER PERFORMANCE
// ============================================================
function updateCounterPerformance(counters) {
    if (!counters || !counters.length) return;
    
    var total = counters.reduce(function(sum, c) { return sum + c.tokensServed; }, 0);
    var peak = counters.reduce(function(max, c) { 
        return c.tokensServed > max.tokensServed ? c : max; 
    }, counters[0]);
    var low = counters.reduce(function(min, c) { 
        return c.tokensServed < min.tokensServed ? c : min; 
    }, counters[0]);
    
    $('#counterTotal').text(total);
    $('#counterPeak').text(peak.counterName + ' (' + peak.tokensServed + ')');
    $('#counterLow').text(low.counterName + ' (' + low.tokensServed + ')');
}

// ============================================================
// UPDATE SERVICE PERFORMANCE
// ============================================================
function updateServicePerformance(data) {
    if (!data) return;
    
    $('#serviceAvgTime').text(data.averageServiceTimeMinutes || 0);
    $('#serviceLongestWait').text(data.longestWaitingMinutes || 0);
    
    var slaClass = data.slaOnTarget ? 'green' : 'orange';
    $('#serviceSLA').html(
        (data.slaCompliancePercentage || 0) + '% ' +
        '<span class="pct-badge ' + slaClass + '">(target ' + (data.slaTargetPercentage || 95) + '%)</span>'
    );
    
    $('#serviceCritical').text(data.tokensCritical || 0);
    $('#serviceCounters').text(data.activeCounters || 0);
}

// ============================================================
// UPDATE QUALITY TARGETS
// ============================================================
function updateQualityTargets(targets) {
    if (!targets || !targets.length) return;
    
    var container = $('#qualityTargets');
    container.empty();
    var metCount = 0;
    
    targets.forEach(function(target) {
        if (target.isMet) metCount++;
        
        container.append(
            '<div class="target-item">' +
                '<span class="label">' + target.name + '</span>' +
                '<span class="target-val">' +
                    target.targetValue + 
                    ' <span class="' + target.statusClass + '">' + target.statusIcon + '</span>' +
                '</span>' +
            '</div>'
        );
    });
    
    $('#qualitySummary').html(
        '<span class="green">✓</span> on target &nbsp;·&nbsp; ' +
        '<span class="red">✗</span> needs improvement &nbsp;·&nbsp; ' +
        metCount + '/' + targets.length + ' met'
    );
}

// ============================================================
// UPDATE TOKEN TREND
// ============================================================
function updateTokenTrend(trend) {
    if (!trend || !trend.length) return;
    
    var container = $('#tokenTrend');
    container.empty();
    var legendHtml = '';
    
    trend.forEach(function(item) {
        container.append(
            '<div class="dist-item">' +
                '<span class="label">' +
                    '<span class="dot" style="background:' + item.colorHex + ';"></span>' +
                    item.status +
                '</span>' +
                '<span class="val">' + item.count + ' <span class="pct">(' + item.percentage + '%)</span></span>' +
            '</div>'
        );
        
        legendHtml +=
            '<span>' +
                '<i class="fas fa-circle" style="color:' + item.colorHex + ';font-size:9px;"></i> ' +
                item.count +
            '</span>';
    });
    
    $('#trendLegend').html(legendHtml);
}

// ============================================================
// UPDATE DEPARTMENT PERFORMANCE
// ============================================================
function updateDepartmentPerformance(departments) {
    if (!departments || !departments.length) {
        $('#departmentPerformance').html('<div style="text-align:center;padding:15px;color:#718096;">No department data</div>');
        return;
    }
    
    var container = $('#departmentPerformance');
    container.empty();
    
    departments.forEach(function(dept) {
        var rateClass = dept.completionRate > 80 ? 'green' : (dept.completionRate > 50 ? 'orange' : 'red');
        container.append(
            '<div class="dist-item">' +
                '<span class="label">' + dept.departmentName + '</span>' +
                '<span class="val">' + dept.completedTokens + '/' + dept.totalTokens + 
                ' <span class="pct">(' + dept.completionRate + '%)</span></span>' +
            '</div>'
        );
    });
}

// ============================================================
// UPDATE RECENT ALERTS
// ============================================================
function updateRecentAlerts(alerts) {
    if (!alerts) return;
    
    var container = $('#recentAlerts');
    container.empty();
    
    var unreadCount = alerts.filter(function(a) { return !a.isRead; }).length;
    $('#alertCount').text(unreadCount + ' new');
    
    if (alerts.length === 0) {
        container.append(
            '<div style="text-align:center;padding:15px;color:#718096;">' +
                '<i class="fas fa-check-circle" style="color:#38a169;"></i> No alerts' +
            '</div>'
        );
        return;
    }
    
    alerts.forEach(function(alert) {
        container.append(
            '<div class="alert-item ' + alert.severityClass + '">' +
                '<i class="fas ' + alert.icon + '" style="color:' + alert.iconColor + ';"></i>' +
                '<span><strong>' + alert.relatedEntity + '</strong> ' + alert.message + '</span>' +
                '<span class="time">' + alert.timeDisplay + '</span>' +
            '</div>'
        );
    });
}

// ============================================================
// UPDATE LIVE QUEUE
// ============================================================
function updateLiveQueue(tokens) {
    if (!tokens) return;
    
    var container = $('#liveQueueBody');
    container.empty();
    
    $('#queueCount').text(tokens.length + ' tokens');
    
    if (tokens.length === 0) {
        container.append(
            '<tr>' +
                '<td colspan="7" style="text-align:center;padding:20px;color:#718096;">' +
                    '<i class="fas fa-check-circle" style="color:#38a169;"></i> No tokens in queue' +
                '</td>' +
            '</tr>'
        );
        return;
    }
    
    tokens.forEach(function(token) {
        var priorityColor = token.priorityColor || '#3182ce';
        container.append(
            '<tr>' +
                '<td><strong>' + (token.tokenNumber || 'N/A') + '</strong></td>' +
                '<td>' + (token.patientName || token.customerName || 'N/A') + '</td>' +
                '<td>' + (token.modalityName || token.servicename || 'General') + '</td>' +
                '<td><span style="color:' + priorityColor + ';font-weight:600;">' + 
                    (token.priorityName || 'Normal') + 
                '</span></td>' +
                '<td><span class="status-badge ' + (token.statusClass || 'waiting') + '">' + 
                    (token.statusName || 'Waiting') + 
                '</span></td>' +
                '<td>' + (token.waitTimeDisplay || '—') + '</td>' +
                '<td>' + (token.queueDateDisplay || '—') + '</td>' +
            '</tr>'
        );
    });
}

// ============================================================
// UPDATE QUEUE LEGEND
// ============================================================
function updateQueueLegend(tokens) {
    if (!tokens) return;
    
    var waiting = tokens.filter(function(t) { return t.statusId === 1; }).length;
    var called = tokens.filter(function(t) { return t.statusId === 2; }).length;
    var scanning = tokens.filter(function(t) { return t.statusId === 3; }).length;
    var reporting = tokens.filter(function(t) { return t.statusId === 4; }).length;
    var critical = tokens.filter(function(t) { return t.statusId === 7; }).length;
    
    $('#waitingCount').text(waiting);
    $('#calledCount').text(called);
    $('#scanningCount').text(scanning);
    $('#reportingCount').text(reporting);
    $('#criticalCount').text(critical);
}

// ============================================================
// UPDATE CHART
// ============================================================
function updateChart(chartData) {
    if (!chartData) return;
    
    var ctx = document.getElementById('counterChart').getContext('2d');
    
    if (dashboardChart) {
        dashboardChart.destroy();
    }
    
    dashboardChart = new Chart(ctx, {
        type: 'line',
        data: {
            labels: chartData.labels || ['9 AM', '10 AM', '11 AM', '12 PM', '1 PM', '2 PM', '3 PM', '4 PM'],
            datasets: chartData.datasets || []
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            interaction: {
                mode: 'index',
                intersect: false,
            },
            plugins: {
                legend: {
                    display: true,
                    position: 'top',
                    labels: {
                        boxWidth: 12,
                        padding: 10,
                        font: { size: 10, weight: '600' },
                        usePointStyle: true,
                        pointStyle: 'circle',
                        color: '#4a5568'
                    }
                },
                tooltip: {
                    backgroundColor: '#1a202c',
                    titleColor: '#fff',
                    bodyColor: '#e2e8f0',
                    borderColor: '#2d3748',
                    borderWidth: 1,
                    padding: 10,
                    cornerRadius: 6,
                    callbacks: {
                        label: function(context) {
                            return context.dataset.label + ': ' + context.parsed.y + ' tokens';
                        }
                    }
                }
            },
            scales: {
                y: {
                    beginAtZero: true,
                    grid: {
                        color: 'rgba(0, 0, 0, 0.05)',
                    },
                    ticks: {
                        stepSize: 5,
                        font: { size: 9 },
                        color: '#718096'
                    }
                },
                x: {
                    grid: {
                        display: false,
                    },
                    ticks: {
                        font: { size: 9 },
                        color: '#718096'
                    }
                }
            },
            elements: {
                line: {
                    borderWidth: 2,
                }
            }
        }
    });
}

// ============================================================
// UPDATE LAST UPDATED TIME
// ============================================================
function updateLastUpdated(timestamp) {
    if (!timestamp) return;
    
    var date = new Date(timestamp);
    var timeString = date.toLocaleTimeString('en-US', { 
        hour: '2-digit', 
        minute: '2-digit', 
        second: '2-digit',
        hour12: true 
    });
    $('#lastUpdated').text(timeString);
}

// ============================================================
// AUTO-REFRESH
// ============================================================
function startAutoRefresh() {
    if (refreshInterval) {
        clearInterval(refreshInterval);
    }
    refreshInterval = setInterval(function() {
        console.log('Auto-refresh triggered...');
        loadDashboardData();
    }, REFRESH_INTERVAL_MS);
}

function stopAutoRefresh() {
    if (refreshInterval) {
        clearInterval(refreshInterval);
        refreshInterval = null;
    }
}

function toggleAutoRefresh() {
    if (refreshInterval) {
        stopAutoRefresh();
        $('#refreshToggle').text('Start Auto-Refresh');
    } else {
        startAutoRefresh();
        $('#refreshToggle').text('Stop Auto-Refresh');
    }
}

// ============================================================
// UI HELPERS
// ============================================================
function showLoading() {
    // Add loading overlay if needed
}

function hideLoading() {
    // Remove loading overlay
}

function showError(message) {
    console.error(message);
    // You can add toast notification here
}

// ============================================================
// EXPOSE GLOBALLY
// ============================================================
window.refreshDashboard = refreshDashboard;
window.toggleAutoRefresh = toggleAutoRefresh;
window.otelCharts = (function () {
    const instances = {};

    function destroyIfExists(canvasId) {
        if (instances[canvasId]) {
            instances[canvasId].destroy();
            delete instances[canvasId];
        }
    }

    function renderTrendChart(canvasId, labels, gelirData, dolulukData) {
        const canvas = document.getElementById(canvasId);
        if (!canvas || typeof Chart === 'undefined') return;
        destroyIfExists(canvasId);

        instances[canvasId] = new Chart(canvas, {
            type: 'bar',
            data: {
                labels: labels,
                datasets: [
                    {
                        type: 'bar',
                        label: 'Aylık Gelir (TL)',
                        data: gelirData,
                        backgroundColor: 'rgba(200, 162, 82, 0.82)',
                        borderColor: '#B58B34',
                        borderWidth: 1,
                        borderRadius: 6,
                        yAxisID: 'yGelir'
                    },
                    {
                        type: 'line',
                        label: 'Doluluk Oranı (%)',
                        data: dolulukData,
                        borderColor: '#121A2B',
                        backgroundColor: 'rgba(18, 26, 43, 0.12)',
                        borderWidth: 3,
                        pointBackgroundColor: '#121A2B',
                        pointRadius: 4,
                        tension: 0.35,
                        fill: false,
                        yAxisID: 'yDoluluk'
                    }
                ]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                interaction: { mode: 'index', intersect: false },
                plugins: {
                    legend: { position: 'top' },
                    tooltip: {
                        callbacks: {
                            label: (ctx) => {
                                if (ctx.dataset.yAxisID === 'yGelir') {
                                    return `${ctx.dataset.label}: ${Number(ctx.raw).toLocaleString('tr-TR', { minimumFractionDigits: 2 })} TL`;
                                }
                                return `${ctx.dataset.label}: %${ctx.raw}`;
                            }
                        }
                    }
                },
                scales: {
                    yGelir: {
                        type: 'linear',
                        position: 'left',
                        beginAtZero: true,
                        title: { display: true, text: 'Gelir (TL)' },
                        grid: { color: 'rgba(0,0,0,0.05)' }
                    },
                    yDoluluk: {
                        type: 'linear',
                        position: 'right',
                        beginAtZero: true,
                        max: 100,
                        title: { display: true, text: 'Doluluk (%)' },
                        grid: { drawOnChartArea: false }
                    }
                }
            }
        });
    }

    function renderDoughnutChart(canvasId, labels, values, colors) {
        const canvas = document.getElementById(canvasId);
        if (!canvas || typeof Chart === 'undefined') return;
        destroyIfExists(canvasId);

        const palette = colors && colors.length ? colors : ['#121A2B', '#C8A252', '#2E7D6B', '#64748B', '#D97706'];
        instances[canvasId] = new Chart(canvas, {
            type: 'doughnut',
            data: {
                labels: labels,
                datasets: [{
                    data: values,
                    backgroundColor: palette.slice(0, labels.length),
                    borderWidth: 2,
                    borderColor: '#FFFFFF'
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                cutout: '62%',
                plugins: {
                    legend: { position: 'bottom' }
                }
            }
        });
    }

    return {
        renderTrendChart,
        renderDoughnutChart,
        destroy: destroyIfExists
    };
})();

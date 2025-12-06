// Chart.js interop for Blazor
export function createChart(canvasId, type, data, options) {
    const ctx = document.getElementById(canvasId);
    if (!ctx) {
        return null;
    }

    // Check if Chart.js is loaded
    if (typeof Chart === 'undefined') {
        return null;
    }

    const chart = new Chart(ctx, {
        type: type,
        data: data,
        options: {
            responsive: true,
            maintainAspectRatio: true,
            ...options
        }
    });

    return {
        destroy: () => {
            chart.destroy();
        },
        update: (newData) => {
            chart.data = newData;
            chart.update();
        }
    };
}

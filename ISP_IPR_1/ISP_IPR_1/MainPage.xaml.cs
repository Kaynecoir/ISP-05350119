using System.Diagnostics;

namespace ISP_IPR_1
{
    public partial class MainPage : ContentPage
    {
        private CancellationTokenSource? _cts;
        private readonly IProgress<double> _progress;

        public MainPage()
        {
            _progress = new Progress<double>(p =>
            {
                progressBar.Progress = p;
                percentLabel.Text = $"{p * 100:F1}%";
            });
            InitializeComponent();
        }
        public async void OnStartClicked(object? obj, EventArgs args)
        {
            _cts = new CancellationTokenSource();
            startButton.IsEnabled = false;
            cancelButton.IsEnabled = true;
            statusLabel.Text = "Вычисление";
            var sw = Stopwatch.StartNew();

            try
            {
                // Task.Run = фон, await = свободная UI-нить
                double result = await Task.Run(
                    () => ComputeIntegral(_cts.Token, _progress));

                statusLabel.Text = result.ToString("F8");
            }
            catch (OperationCanceledException)
            {
                statusLabel.Text = "Задание отменено";
            }
            finally
            {
                _cts.Dispose();
                _cts = null;
                startButton.IsEnabled = true;
                cancelButton.IsEnabled = false;
                progressBar.Progress = 0;
                percentLabel.Text = $"{sw.Elapsed.TotalSeconds:F1} с";
            }

        }

        private void OnCancelClicked(object? sender, EventArgs e) => _cts?.Cancel();

        private double ComputeIntegral(CancellationToken token, IProgress<double> progress)
        {
            const double step = 0.000_001;
            const int inner = 100;
            int n = (int)Math.Round(1.0 / step);
            double sum = 0;

            for (int i = 0; i < n; i++)
            {
                token.ThrowIfCancellationRequested();

                double x = i * step;
                double junk = 0;
                for (int j = 0; j < inner; j++) junk += x * j;
                sum += Math.Sin(x) * step;

                if (i % 10_000 == 0) _progress.Report((double)i / n);
            }
            return sum;
        }
    }
}

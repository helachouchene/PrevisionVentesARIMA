using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Globalization;
using System.Collections.Generic;

namespace PrevisionVentesARIMA
{
    public partial class Form1 : Form
    {
        private DataTable? salesData; // Nullable pour éviter CS8618

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Méthode ajoutée pour éviter l'erreur CS1061
            lblResult.Text = "Chargez un fichier CSV pour commencer";
        }

        private void btnLoadCsv_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "CSV files (*.csv)|*.csv";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string path = openFileDialog1.FileName;
                    salesData = LoadCsv(path);
                    MessageBox.Show($"Fichier chargé avec succès ! {salesData.Rows.Count} lignes importées.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur lors du chargement du fichier : {ex.Message}");
                }
            }
        }

        private DataTable LoadCsv(string filePath)
        {
            var table = new DataTable();
            table.Columns.Add("Article", typeof(string));
            table.Columns.Add("Date", typeof(DateTime));
            table.Columns.Add("Quantite", typeof(double));

            var lines = File.ReadAllLines(filePath);

            // Skip header if exists
            var dataLines = lines.Skip(1);

            foreach (var line in dataLines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                var parts = line.Split(',');
                if (parts.Length >= 3)
                {
                    try
                    {
                        string article = parts[0].Trim();
                        DateTime date = DateTime.Parse(parts[1].Trim());
                        double quantite = double.Parse(parts[2].Trim(), CultureInfo.InvariantCulture);

                        table.Rows.Add(article, date, quantite);
                    }
                    catch (Exception ex)
                    {
                        // Skip invalid lines
                        continue;
                    }
                }
            }

            return table;
        }

        private void btnPredict_Click(object sender, EventArgs e)
        {
            if (salesData == null || salesData.Rows.Count == 0)
            {
                MessageBox.Show("Veuillez charger un fichier CSV d'abord.");
                return;
            }

            try
            {
                // Grouper les données par MOIS
                var grouped = salesData.AsEnumerable()
                    .GroupBy(row => new
                    {
                        Article = row.Field<string>("Article"),
                        // Regrouper par année et mois
                        Year = row.Field<DateTime>("Date").Year,
                        Month = row.Field<DateTime>("Date").Month
                    })
                    .Select(g => new
                    {
                        g.Key.Article,
                        Date = new DateTime(g.Key.Year, g.Key.Month, 1), // Premier jour du mois
                        TotalQuantite = g.Sum(r => r.Field<double>("Quantite"))
                    })
                    .OrderBy(x => x.Date)
                    .ToList();

                if (grouped.Count == 0)
                {
                    MessageBox.Show("Aucune donnée valide trouvée.");
                    return;
                }

                var articleName = grouped.First().Article;
                var timeSeries = grouped.Select(x => x.TotalQuantite).ToArray();

                if (timeSeries.Length < 3)
                {
                    MessageBox.Show("Pas assez de données pour faire une prévision (au moins 3 mois nécessaires).");
                    return;
                }

                // Prévision pour les 6 prochains mois
                var forecast = SimpleMovingAverageForecast(timeSeries, 6);

                string result = $"🔮 Prévision des 6 prochains MOIS pour : {articleName}\n\n";

                for (int i = 0; i < forecast.Length; i++)
                {
                    var nextMonth = grouped.Last().Date.AddMonths(i + 1);
                    result += $"📅 {nextMonth:MMMM yyyy} : {forecast[i]:F2} unités\n";
                }

                // Ajouter info détaillée sur l'analyse
                result += $"\n📊 Analyse détaillée :\n";
                result += $"📈 {grouped.Count} mois de données analysés\n";
                result += $"📈 Fenêtre d'analyse : {Math.Min(Math.Max(3, timeSeries.Length / 3), 12)} mois\n";
                result += $"📈 Moyenne mensuelle globale : {timeSeries.Average():F2}\n";
                result += $"📈 Moyenne pondérée récente : {CalculateWeightedAverage(timeSeries, Math.Min(Math.Max(3, timeSeries.Length / 3), 12)):F2}\n";
                result += $"📈 Tendance détectée : {CalculateEnhancedTrend(timeSeries):F2} unités/mois\n";
                result += $"📈 Volatilité : {(CalculateVolatility(timeSeries, Math.Min(Math.Max(3, timeSeries.Length / 3), 12)) * 100):F1}%\n";
                result += $"📈 Dernier mois : {grouped.Last().Date:MMMM yyyy} - {grouped.Last().TotalQuantite:F2} unités\n";

                // Afficher les données historiques des derniers mois
                result += $"\n📊 Historique des 6 derniers mois :\n";
                var lastSixMonths = grouped.TakeLast(6).ToList();
                foreach (var month in lastSixMonths)
                {
                    result += $"📅 {month.Date:MMMM yyyy} : {month.TotalQuantite:F2} unités\n";
                }

                lblResult.Text = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la prévision : {ex.Message}");
            }
        }

        // Méthode améliorée de prévision adaptative
        private double[] SimpleMovingAverageForecast(double[] timeSeries, int forecastPeriods)
        {
            var forecast = new double[forecastPeriods];

            // 1. FENÊTRE ADAPTATIVE - Plus de données = fenêtre plus large
            int windowSize = Math.Min(Math.Max(3, timeSeries.Length / 3), 12); // Entre 3 et 12 mois

            // 2. MOYENNE PONDÉRÉE - Les mois récents ont plus d'importance
            double weightedAverage = CalculateWeightedAverage(timeSeries, windowSize);

            // 3. TENDANCE RENFORCÉE - Calcul sur plusieurs périodes
            double trend = CalculateEnhancedTrend(timeSeries);

            // 4. DÉTECTION DE SAISONNALITÉ
            double seasonalFactor = DetectSeasonality(timeSeries);

            // 5. VOLATILITÉ pour ajuster la confiance
            double volatility = CalculateVolatility(timeSeries, windowSize);

            // 6. GÉNÉRER LES PRÉVISIONS
            for (int i = 0; i < forecastPeriods; i++)
            {
                // Base : moyenne pondérée + tendance
                double baseForecast = weightedAverage + (trend * (i + 1));

                // Ajustement saisonnier (si cycle détecté)
                double seasonalAdjustment = 1.0;
                if (timeSeries.Length >= 12) // Au moins 1 an de données
                {
                    int seasonIndex = (timeSeries.Length + i) % 12;
                    seasonalAdjustment = GetSeasonalAdjustment(timeSeries, seasonIndex);
                }

                // Ajustement par volatilité
                double volatilityAdjustment = 1.0 + (volatility * 0.1 * Math.Sin(i * 0.5));

                // Prévision finale
                forecast[i] = Math.Max(0, baseForecast * seasonalAdjustment * volatilityAdjustment);
            }

            return forecast;
        }

        // Calcule une moyenne pondérée (les mois récents comptent plus)
        private double CalculateWeightedAverage(double[] timeSeries, int windowSize)
        {
            var recentData = timeSeries.TakeLast(windowSize).ToArray();
            double weightedSum = 0;
            double totalWeight = 0;

            for (int i = 0; i < recentData.Length; i++)
            {
                double weight = i + 1; // Poids croissant pour les données récentes
                weightedSum += recentData[i] * weight;
                totalWeight += weight;
            }

            return totalWeight > 0 ? weightedSum / totalWeight : timeSeries.Average();
        }

        // Calcule une tendance renforcée sur plusieurs périodes
        private double CalculateEnhancedTrend(double[] timeSeries)
        {
            if (timeSeries.Length < 4) return 0;

            // Tendance sur les 6 derniers mois (ou moins si pas assez de données)
            int trendWindow = Math.Min(6, timeSeries.Length);
            var recentData = timeSeries.TakeLast(trendWindow).ToArray();

            // Régression linéaire simple
            double sumX = 0, sumY = 0, sumXY = 0, sumXX = 0;

            for (int i = 0; i < recentData.Length; i++)
            {
                sumX += i;
                sumY += recentData[i];
                sumXY += i * recentData[i];
                sumXX += i * i;
            }

            double n = recentData.Length;
            double slope = (n * sumXY - sumX * sumY) / (n * sumXX - sumX * sumX);

            return slope; // Tendance non atténuée
        }

        // Détecte la saisonnalité (retourne un facteur multiplicateur)
        private double DetectSeasonality(double[] timeSeries)
        {
            if (timeSeries.Length < 12) return 1.0;

            // Calcule la variation saisonnière
            double[] monthlyAverages = new double[12];
            int[] monthCounts = new int[12];

            for (int i = 0; i < timeSeries.Length; i++)
            {
                int monthIndex = i % 12;
                monthlyAverages[monthIndex] += timeSeries[i];
                monthCounts[monthIndex]++;
            }

            // Moyenne par mois
            for (int i = 0; i < 12; i++)
            {
                if (monthCounts[i] > 0)
                    monthlyAverages[i] /= monthCounts[i];
            }

            // Calcule l'écart-type des moyennes mensuelles
            double globalAverage = monthlyAverages.Where(x => x > 0).Average();
            double seasonalVariation = monthlyAverages.Where(x => x > 0)
                .Select(x => Math.Abs(x - globalAverage) / globalAverage)
                .Average();

            return seasonalVariation; // Plus de variation = plus de saisonnalité
        }

        // Ajustement saisonnier pour un mois donné
        private double GetSeasonalAdjustment(double[] timeSeries, int monthIndex)
        {
            if (timeSeries.Length < 12) return 1.0;

            // Collecte les valeurs pour ce mois
            var monthValues = new List<double>();
            for (int i = monthIndex; i < timeSeries.Length; i += 12)
            {
                monthValues.Add(timeSeries[i]);
            }

            if (monthValues.Count == 0) return 1.0;

            double monthAverage = monthValues.Average();
            double globalAverage = timeSeries.Average();

            return globalAverage > 0 ? monthAverage / globalAverage : 1.0;
        }

        // Calcule la volatilité des données
        private double CalculateVolatility(double[] timeSeries, int windowSize)
        {
            var recentData = timeSeries.TakeLast(windowSize).ToArray();
            if (recentData.Length < 2) return 0;

            double average = recentData.Average();
            double variance = recentData.Select(x => Math.Pow(x - average, 2)).Average();
            double stdDev = Math.Sqrt(variance);

            return average > 0 ? stdDev / average : 0; // Coefficient de variation
        }

        private void lblResult_Click(object sender, EventArgs e)
        {
            // Méthode vide pour gérer le clic sur le label
        }
    }
}
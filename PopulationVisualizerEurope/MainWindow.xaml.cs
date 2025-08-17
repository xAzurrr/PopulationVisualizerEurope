using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;
using OxyPlot.Legends;
using System.IO;
using System.Security.Cryptography;
using System.Globalization;

// [ https://oxyplot.readthedocs.io/en/latest/views/tracker.html ] Documentation for OxyPlot <WICHTIG> Später entfernen, wenn ich fertig bin
////////////////////////////////////////////////////////////////////////////////////////////////////
// ---> ALLES WAS MIT <WICHTIG> MARKIERT IST MUSS ICH SPÄTER NOCHMAL CHECKEN UND DANN LÖSCHEN <---//
////////////////////////////////////////////////////////////////////////////////////////////////////
namespace PopulationVisualizerEurope
{
    
    public partial class MainWindow : Window
    {
        private List<(string Country, int Year, double Population)> records = new(); // List to hold the population records, we use a list of tuples for simplicity

        private void UpdatePopulationChart()
        {
            var selectedCountries = lstCountryBox.SelectedItems.Cast<string>().ToHashSet(); // or .ToList() // gets the countries that are selected in the list box, hastset is used for faster lookup | <WICHTIG> nochmal nachprüfen | evtl einfach nur ToList() verwenden

            var plotModel = new PlotModel
            {
                Title = "Population of European Countries [2000-2025]" // title of the plot <WITCHTIG> evtl ein besseren titel nehmen 
            };

            plotModel.Legends.Add(new Legend // legend that shows countries, can be clicked to toggle the chart
            {
                LegendPlacement     = LegendPlacement.Outside,   // legend is outside of the plot
                LegendPosition      = LegendPosition.RightTop,   // legend is plaed at the right top 
                LegendOrientation   = LegendOrientation.Vertical
            });

            plotModel.Axes.Add(new LinearAxis
            {
                Position        = AxisPosition.Bottom, // setzt die xachse unten
                Title           = "Year", // titel der xachse, hier Year
                MinimumPadding  = 0.05, // fügt einen kleinen abstand am anfang der xachse hinzu, 0.05 steht für 5% wird im meisten fällen nicht benötigt doch die meisten nutzen es als guten standard
                MaximumPadding  = 0.05, // das gleiche wie oben nur für das ende der xachse
                MajorStep       = 5, // für jedes 5 jahr wird eine markierung gesetzt
                MinorStep       = 1, // wie oben nur für jedes 1 jahr
                Minimum         = 2000, // programm ist für die jahre 2000 bis 2025 gedacht, deshalb setzt ich minimum auf 2000
                Maximum         = 2025 // das gleiche wie oben nur für das maximum in diesem fall 2025
            });

            plotModel.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Left, // set the y-axis to the left side to symolize the population
                Title = "Population", // title for the yaxcis
                StringFormat = "N0", // oxyplot uses N0 to format the population nmbesrs with commas
            });

            foreach (var _country in records.Where(records => selectedCountries.Contains(records.Country)).GroupBy(records => records.Country)) // hier wird die liste der records nach den ländern gruppiert, die in der liste der ausgewählten länder sind 
            {
                var populationSeries = new LineSeries // Lineseries wird verwendet um die daten zu visualieren, es gibt auch andere wie BarSeries oder AreaSeries <WICHTIG> Noch mehr varianten ausprobieren Lineseries ist aber am besten so far
                {
                    Title       = _country.Key, // hier wird der tital aus dem gruppierten land gesetzt, _country.key ist der name des landes 
                    MarkerType  = MarkerType.Circle, // hier wird der typ des markers gesetzt es gibt verschiedene marker typen wie, Circle, Square, Triangle, Diamond, Cross und Plus <WICHTIG> noch mehr marker typen herausfinden
                    MarkerSize  = 2
                };
                 
                foreach (var record in _country.OrderBy(_records => _records.Year)) // hier wird die folge der records nach dem jahr sortiert damit es von links nach rechts geht
                {
                    populationSeries.Points.Add(new DataPoint(record.Year, record.Population)); // hier wird jeweils der punkt der linieie hinzugefügt, der aus bevölkuuerung und jar besteht
                }

                plotModel.Series.Add(populationSeries); // hier wird die linie der serie zum plotmodel hinzugefügt damit sie später angezeigt wird 

            }

            PopulationPlotView.Model = plotModel; // hier wird das plotmodel dem plotview zugewiesen damit es angezeigt wird 

        }

        public MainWindow()
        {
            InitializeComponent();

            string csvFilePath = "population_europe_2000-2025.csv"; // Path to the CSV file that contains the population data

            if (!File.Exists(csvFilePath)) // check if the CSV file exists
            {
                MessageBox.Show("file not found: " + csvFilePath,
                    "[Error]",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return; // Exist the application if the file does not exist or is invalid
            }

            string[] csvLines = File.ReadAllLines(csvFilePath); // Read all lines from the CSV file (to later pare them and check if the file is valid and not empty)


            if (csvLines.Length < 1 || csvLines.Length == 1)
            {
                MessageBox.Show("file is empty or has no valid data: ",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return; // Exit the application if the file is empty or is invalid
            }


            records = csvLines // split the CSV file into lines 
                .Skip(1) // skips the first line (header) 
                .Select(csvRow  => csvRow 
                .Split(";")) // splites each line into fields
                .Where(fields   => fields.Length == 3) // removes lines that do not have 3 field (County, Year, Population)
                .Select(fields  => // parses (transfroms) each line into tuple of (Coubtry, year, Population)
                {
                    string country          = fields[0];
                    bool isYearValid        = int.TryParse(fields[1], NumberStyles.Number, CultureInfo.InvariantCulture, out int yearValue); // tries to parse the year field into an integer
                    bool isPopulationValid  = double.TryParse(fields[2], NumberStyles.Number, CultureInfo.InvariantCulture, out double populationValue); // tries to parsse the poplation field into a double 
                    return (Country: country, Year: isYearValid ? yearValue : 0, Population: isPopulationValid ? populationValue : 0); // returns a tuple of (Country, Year, population) with the parsed values, 0 is used for invalid values | <WICHTIG> nochmal nachprüfen |
                })
                .Where(_records => _records.Year > 0 && _records.Population > 0) // records that have invalid year or population values are removed from the list 
                .ToList();

            var countries = records.Select(_country => _country.Country)
                .Distinct()
                .OrderBy(_country => _country)
                .ToList();
            lstCountryBox.ItemsSource = countries; // Populates the list box with the record countries, so it can be used to select a country later for visulation
            lstCountryBox.SelectionMode = System.Windows.Controls.SelectionMode.Extended; // allows to select multiple contries with shift, system.windows,controlls has to be used because oxy has its own one 
            lstCountryBox.SelectAll(); // sets the selection mode to all by default for a better first time impression
            lstCountryBox.SelectionChanged += lstCountryBox_SelectionChanged;

            UpdatePopulationChart(); // calls the method to update the chart

        }

        private void lstCountryBox_SelectionChanged(Object sender, SelectionChangedEventArgs e)
        {
            UpdatePopulationChart(); // calls the method to update the chart when the selection of the list box changes 
        }

        private void btnShowAll_Click(object sender, RoutedEventArgs e)
        {
            lstCountryBox.SelectAll(); // selects all countries in the event handlder of the button click event
        }

        private void btnInfo_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("You can select multipile contries by holding down Ctrl or Shift while clicking on the country names.\n\n" +
                "• Hold Ctrl to select or deselect individual countries.\n" +
                "• Hold Shift to select a range of countries.",
                "[Information] [Made by Noah Azur Nacar]",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}
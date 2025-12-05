namespace MauiApp1;

public partial class information : ContentPage
{
	public information()
	{
		InitializeComponent();

        // Add info units
        var units = new List<string>
        {
            "Bit",
            "Byte",
            "Kilobyte",
            "Megabyte",
            "Gigabyte"
        };

        FromPicker.ItemsSource = units;
        ToPicker.ItemsSource = units;

        FromPicker.SelectedIndex = 0; // Bit
        ToPicker.SelectedIndex = 1;   // Byte

        InputEntry.TextChanged += Convert;
        FromPicker.SelectedIndexChanged += Convert;
        ToPicker.SelectedIndexChanged += Convert;

        Convert(null, null);
    }

	private void Convert(object sender, EventArgs e)
	{
		if (!double.TryParse(InputEntry.Text, out double input)) return;

		double bits = input;

		switch (FromPicker.SelectedItem.ToString())
		{
			case "Byte": bits = input * 8; break;
			case "Kilobyte": bits = input * 8 * 1024; break;
			case "Megabyte": bits = input * 8 * 1024 * 1024; break;
			case "Gigabyte": bits = input * 8 * 1024 * 1024 * 1024L; break;
		}

		double result = bits;
		switch (ToPicker.SelectedItem.ToString())
		{
			case "Byte": result = bits / 8; break;
			case "Kilobyte": result = bits / (8 * 1024); break;
			case "Megabyte": result = bits / (8 * 1024 * 1024); break;
			case "Gigabyte": result = bits / (8L * 1024 * 1024 * 1024); break; 
		}

		OutputLabel.Text = result.ToString("0.####");
	}
}
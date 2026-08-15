// --------------------------------------------------------------------------------------------------------------------
// <copyright file="PrimeCalculator.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   The main form.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace PrimeCalculator;

/// <summary>
/// The main form.
/// </summary>
public partial class PrimeCalculator : Form
{
    /// <summary>
    /// The calculator.
    /// </summary>
    private readonly IPrimeCalc calculator = new PrimeCalc();

    /// <summary>
    /// The language manager.
    /// </summary>
    private readonly ILanguageManager languageManager = new LanguageManager();

    /// <summary>
    /// The number of the last check, or <c>null</c> if the last input was not a number.
    /// </summary>
    private int? lastNumber;

    /// <summary>
    /// The key of the word that describes the last result, or an empty string as long as the button was not
    /// pressed yet. The key is kept instead of the finished text, so that the answer can be written again in
    /// another language.
    /// </summary>
    private string lastResultKey = string.Empty;

    /// <summary>
    /// Initializes a new instance of the <see cref="PrimeCalculator"/> class.
    /// </summary>
    public PrimeCalculator()
    {
        this.InitializeComponent();
        this.InitializeCaption();
        this.InitializeLanguageManager();
        this.LoadLanguagesToCombo();
    }

    /// <summary>
    /// Initializes the caption.
    /// </summary>
    private void InitializeCaption()
    {
        this.Text = Application.ProductName + @" " + Application.ProductVersion;
    }

    /// <summary>
    /// Handles the key down event on the masked text box.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="e">The event args.</param>
    private void MaskedTextBoxPrimeKeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            this.ButtonPrimeCalcClick(sender, e);
        }
    }

    /// <summary>
    /// Initializes the language manager.
    /// </summary>
    private void InitializeLanguageManager()
    {
        this.languageManager.SetCurrentLanguage("de-DE");
        this.languageManager.OnLanguageChanged += this.OnLanguageChanged!;
    }

    /// <summary>
    /// Loads the languages to the combo box.
    /// </summary>
    private void LoadLanguagesToCombo()
    {
        foreach (var lang in this.languageManager.GetLanguages())
        {
            this.comboBoxLanguage.Items.Add(lang.Name);
        }

        this.comboBoxLanguage.SelectedIndex = 0;
    }

    /// <summary>
    /// Handles the language changed event.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="e">The event args.</param>
    private void ComboBoxLanguageSelectedIndexChanged(object sender, EventArgs e)
    {
        var selectedItem = this.comboBoxLanguage.SelectedItem?.ToString();

        if (string.IsNullOrWhiteSpace(selectedItem))
        {
            return;
        }

        this.languageManager.SetCurrentLanguageFromName(selectedItem);
    }

    /// <summary>
    /// Handles the language changed event.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="e">The event args.</param>
    private void OnLanguageChanged(object sender, EventArgs e)
    {
        this.buttonPrimeCalc.Text = this.languageManager.GetCurrentLanguage().GetWord("CalculatePrime");
        this.ShowLastResult();
    }

    /// <summary>
    /// Handles the check button click.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="e">The event args.</param>
    private void ButtonPrimeCalcClick(object sender, EventArgs e)
    {
        try
        {
            var isParsedSuccessfully = int.TryParse(this.maskedTextBoxPrime.Text, out var number);

            if (isParsedSuccessfully)
            {
                this.lastNumber = number;
                this.lastResultKey = this.calculator.Calc(number) ? "IsPrime" : "IsntPrime";
            }
            else
            {
                this.lastNumber = null;
                this.lastResultKey = "NoNumber";
            }

            this.ShowLastResult();
        }
        catch (Exception ex)
        {
            var title = this.languageManager.GetWord("ErrorTitle");
            var text = $"{ex.Message}{Environment.NewLine}{Environment.NewLine}{ex.StackTrace}";
            MessageBox.Show(text, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>
    /// Writes the last result into the rich text box in the current language. Does nothing as long as the
    /// button was not pressed yet, so that the box stays empty at startup.
    /// </summary>
    private void ShowLastResult()
    {
        if (this.lastResultKey.Length == 0)
        {
            return;
        }

        var word = this.languageManager.GetWord(this.lastResultKey);
        this.richTextBoxPrime.Text = this.lastNumber is null ? $@"{word}" : $@"{this.lastNumber} {word}";
    }
}

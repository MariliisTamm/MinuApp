using System;
using System.Collections.Generic;
using System.Text;

namespace MinuApp
{
    public class GridPage : ContentPage
    {
        Grid peaGrid;
        Grid? gr3X3;                 // 3x3 ruudustik (luuakse Switchiga)
        Picker picker;
        Image image;
        Switch swGrid, swPilt;
        Random rnd = new Random();

        public GridPage()
        {
            Title = "5.1 Grid";

            // ===== 1. Ruudustik: 4 rida, 2 veergu =====
            peaGrid = new Grid
            {
                Padding = 10,
                RowSpacing = 10,
                ColumnSpacing = 10,
                RowDefinitions =
            {
                new RowDefinition { Height = GridLength.Auto },                          // Picker – nii kõrge kui vaja
                new RowDefinition { Height = new GridLength(2, GridUnitType.Star) },     // pilt – 2 osa
                new RowDefinition { Height = new GridLength(3, GridUnitType.Star) },     // 3x3 grid – 3 osa
                new RowDefinition { Height = new GridLength(60) },                       // lülitid – täpselt 60
                new RowDefinition { Height = GridLength.Auto }                           // navigatsioon – nii kõrge kui vaja
            },
                ColumnDefinitions =
            {
                new ColumnDefinition { Width = GridLength.Star },
                new ColumnDefinition { Width = GridLength.Star }
            }
            };

            // ===== 2. Elemendid =====
            picker = new Picker
            {
                Title = "Vali pilt",
                ItemsSource = new List<string> { "Pilt 1", "Pilt 2", "Pilt 3" }
            };
            picker.SelectedIndexChanged += Picker_SelectedIndexChanged;

            image = new Image { Source = "dotnet_bot.png", Aspect = Aspect.AspectFit };

            swGrid = new Switch { IsToggled = false };
            swGrid.Toggled += SwGrid_Toggled;

            swPilt = new Switch { IsToggled = true };
            swPilt.Toggled += (s, e) => image.IsVisible = e.Value;

            // ===== 3. Paigutus: Add(element, VEERG, RIDA) =====
            peaGrid.Add(picker, 0, 0);
            Grid.SetColumnSpan(picker, 2);          // üle 2 veeru

            peaGrid.Add(image, 0, 1);
            Grid.SetColumnSpan(image, 2);

            peaGrid.Add(Luliti("Näita gridi", swGrid), 0, 3);
            peaGrid.Add(Luliti("Näita pilti", swPilt), 1, 3);

            var nav = StartPage.LooNavigatsioon(Navigation, 12);
            peaGrid.Add(nav, 0, 4);
            Grid.SetColumnSpan(nav, 2); // venita nupud üle kahe veeru keskele

            Content = peaGrid;
        }

        // ----- Picker: vali pilt -----
        private void Picker_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (picker.SelectedIndex == -1) return;      // midagi pole valitud
                                                         // NB! pilt1.png, pilt2.png, pilt3.png peavad olema kaustas Resources/Images
            image.Source = $"pilt{picker.SelectedIndex + 1}.png";
        }

        // ----- Switch: näita / peida 3x3 ruudustik -----
        private void SwGrid_Toggled(object? sender, ToggledEventArgs e)
        {
            if (e.Value)
            {
                gr3X3 = Tee_grid3X3();
                peaGrid.Add(gr3X3, 0, 2);
                Grid.SetColumnSpan(gr3X3, 2);
            }
            else if (gr3X3 != null)
            {
                peaGrid.Remove(gr3X3);                   // eemaldame just selle elemendi
                gr3X3 = null;
            }
        }

        // ===== Samm 2: 3x3 Grid tsükliga =====
        private Grid Tee_grid3X3()
        {
            Grid g = new Grid { RowSpacing = 4, ColumnSpacing = 4 };

            for (int i = 0; i < 3; i++)
            {
                g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Star });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
            }

            for (int r = 0; r < 3; r++)
            {
                for (int c = 0; c < 3; c++)
                {
                    BoxView kast = new BoxView
                    {
                        Color = JuhuslikVarv(),
                        CornerRadius = 8
                    };
                    g.Add(kast, c, r);              // veerg c, rida r

                    int rida = r;                   // koopiad! (vt teooria)
                    int veerg = c;

                    TapGestureRecognizer tap = new TapGestureRecognizer();
                    tap.Tapped += async (s, args) =>
                    {
                        kast.Color = JuhuslikVarv();
                        await DisplayAlertAsync("Koordinaadid", $"Lahter on: rida {rida}, veerg {veerg}", "Selge");
                    };
                    kast.GestureRecognizers.Add(tap);
                }
            }
            return g;
        }

        Color JuhuslikVarv() => Color.FromRgb(rnd.Next(256), rnd.Next(256), rnd.Next(256));

        // Silt + lüliti kõrvuti
        View Luliti(string tekst, Switch sw) => new HorizontalStackLayout
        {
            Spacing = 8,
            HorizontalOptions = LayoutOptions.Center,
            VerticalOptions = LayoutOptions.Center,
            Children = { new Label { Text = tekst, VerticalOptions = LayoutOptions.Center }, sw }
        };
    }
}

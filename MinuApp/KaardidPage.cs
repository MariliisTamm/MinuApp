using Microsoft.Maui.Controls.Shapes;
using System;
using System.Collections.Generic;
using System.Text;

namespace MinuApp
{
    public class KaardidPage : ContentPage
    {
        readonly List<Border> kaardid = new List<Border>();

        public KaardidPage()
        {
            Title = "5.2 Kaardid";
            BackgroundColor = Color.FromArgb("#F2F2F7");

            // 2 veergu, read tekivad automaatselt (Auto)
            Grid galerii = new Grid
            {
                Padding = 12,
                RowSpacing = 12,
                ColumnSpacing = 12,
                ColumnDefinitions =
            {
                new ColumnDefinition { Width = GridLength.Star },
                new ColumnDefinition { Width = GridLength.Star }
            },
                RowDefinitions =
            {
                new RowDefinition { Height = GridLength.Auto },
                new RowDefinition { Height = GridLength.Auto },
                new RowDefinition { Height = GridLength.Auto },
                new RowDefinition { Height = GridLength.Auto },
                new RowDefinition { Height = GridLength.Auto }
            }
            };

            // ----- Suur kaart üle kahe veeru (Image) -----
            Border suur = LooKaart("Päeva pilt", new Image { Source = "dotnet_bot.png", HeightRequest = 140 }, "#E8EAF6");
            galerii.Add(suur, 0, 0);
            Grid.SetColumnSpan(suur, 2);

            // ----- Väikesed kaardid -----
            string[,] andmed =
            {
            { "Kass",  "🐱", "#FFF3E0" },
            { "Koer",  "🐶", "#E3F2FD" },
            { "Rebane","🦊", "#FBE9E7" },
            { "Jänes", "🐰", "#F3E5F5" }
        };

            for (int i = 0; i < andmed.GetLength(0); i++)
            {
                Label emoji = new Label { Text = andmed[i, 1], FontSize = 54, HorizontalOptions = LayoutOptions.Center };
                Border kaart = LooKaart(andmed[i, 0], emoji, andmed[i, 2]);

                int rida = 1 + i / 2;          // 0,1 -> rida 1; 2,3 -> rida 2
                int veerg = i % 2;             // 0,1,0,1
                galerii.Add(kaart, veerg, rida);
            }

            // ----- Lülitid: muudame kõigi kaartide välimust -----
            Switch nurgadSwitch = new Switch { IsToggled = true };
            nurgadSwitch.Toggled += (s, e) =>
            {
                foreach (Border k in kaardid)
                    k.StrokeShape = new RoundRectangle { CornerRadius = e.Value ? 16 : 0 };
            };

            Switch varjudSwitch = new Switch { IsToggled = true };
            varjudSwitch.Toggled += (s, e) =>
            {
                foreach (Border k in kaardid)
                    k.Shadow = e.Value ? LooVari() : null!;
            };

            Grid lylitid = new Grid
            {
                ColumnDefinitions = { new ColumnDefinition { Width = GridLength.Star }, new ColumnDefinition { Width = GridLength.Star } }
            };
            lylitid.Add(Luliti("Ümarad nurgad", nurgadSwitch), 0, 0);
            lylitid.Add(Luliti("Varjud", varjudSwitch), 1, 0);
            galerii.Add(lylitid, 0, 3);
            Grid.SetColumnSpan(lylitid, 2);

            var nav = StartPage.LooNavigatsioon(Navigation, -1);
            galerii.Add(nav, 0, 4);
            Grid.SetColumnSpan(nav, 2); // venita nupud üle kahe veeru keskele

            Content = new ScrollView { Content = galerii };
        }

        // Üks kaart: Border + sisu + pealkiri
        Border LooKaart(string pealkiri, View sisu, string taustVarv)
        {
            Border kaart = new Border
            {
                BackgroundColor = Color.FromArgb(taustVarv),
                Stroke = Colors.LightGray,                         // äärise värv (Frame: BorderColor)
                StrokeThickness = 1,
                StrokeShape = new RoundRectangle { CornerRadius = 16 }, // ümarad nurgad (Frame: CornerRadius)
                Shadow = LooVari(),                                // vari (Frame: HasShadow)
                Padding = 12,
                Content = new VerticalStackLayout
                {
                    Spacing = 6,
                    Children =
                {
                    sisu,
                    new Label { Text = pealkiri, FontSize = 16, FontAttributes = FontAttributes.Bold, HorizontalOptions = LayoutOptions.Center }
                }
                }
            };

            // Klõps kaardil: väike animatsioon + teade
            TapGestureRecognizer tap = new TapGestureRecognizer();
            tap.Tapped += async (s, e) =>
            {
                await kaart.ScaleToAsync(0.92, 100);
                await kaart.ScaleToAsync(1.0, 100);
                await DisplayAlertAsync(pealkiri, $"Valisid kaardi „{pealkiri}“", "OK");
            };
            kaart.GestureRecognizers.Add(tap);

            kaardid.Add(kaart);
            return kaart;
        }

        Shadow LooVari() => new Shadow
        {
            Brush = Colors.Black,
            Opacity = 0.2f,
            Radius = 8,
            Offset = new Point(0, 3)
        };

        View Luliti(string tekst, Switch sw) => new HorizontalStackLayout
        {
            Spacing = 8,
            HorizontalOptions = LayoutOptions.Center,
            Children = { new Label { Text = tekst, VerticalOptions = LayoutOptions.Center }, sw }
        };
    }
}

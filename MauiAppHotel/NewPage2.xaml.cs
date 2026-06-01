using System.Drawing;
using System.Reflection.Emit;
using static System.Net.Mime.MediaTypeNames;

<? xml version = "1.0" encoding = "utf-8" ?>
< ContentPage xmlns = "http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns: x = "http://schemas.microsoft.com/winfx/2009/xaml"
             x: Class = "MauiAppHotel.Sobre"
             Title = "Sobre o App" >

    < VerticalStackLayout Padding = "30" Spacing = "20" VerticalOptions = "Center" >


        < Image Source = "dotnet_bot.png"
               HeightRequest = "150"
               HorizontalOptions = "Center" />

        < Label Text = "App Hotel"
               FontSize = "32"
               FontAttributes = "Bold"
               HorizontalOptions = "Center" />

        < Label Text = "Projeto desenvolvido para a Agenda 13 do curso Técnico em Desenvolvimento de Sistemas."
               FontSize = "16"
               HorizontalTextAlignment = "Center" />

        < BoxView HeightRequest = "1" Color = "Gray" Margin = "0, 10" />

        < Label Text = "Desenvolvedor:"
               FontSize = "18"
               FontAttributes = "Bold"
               HorizontalOptions = "Center" />


        < Label Text = "Felipe de Freitas Ribeiro"
               FontSize = "22"
               TextColor = "DarkBlue"
               HorizontalOptions = "Center" />

        < Label Text = "Ano de Desenvolvimento: 2026"
               FontSize = "16"
               HorizontalOptions = "Center" />

    </ VerticalStackLayout >
</ ContentPage >
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.Windows.Forms;
using System.Text.Json.Nodes;
using Newtonsoft.Json.Linq;

namespace WebApi
{

   public partial class Form1 : Form
   {
      // dictionary hold the key-value pairs now
      Dictionary<string, string> dictCountries = new Dictionary<string, string>();
      Dictionary<string, string> dictCapitalData = new Dictionary<string, string>();
      Dictionary<string, string[]> dictCountryCities = new Dictionary<string, string[]>();

      string weatherApiID = "18b213c37b6dc3b01638cc971811eefe";

      public Form1()
      {
         InitializeComponent();
         InitializeCountries();
      }

      private async void GetCountries()
      {
         dictCountries.Clear();
         using (HttpClient client = new HttpClient())
         {
            var url = "https://countriesnow.space/api/v0.1/countries/capital";
            string response = await client.GetStringAsync(url);
            var node = JsonNode.Parse(response);
            var arrCountries = node["data"].AsArray();

            foreach (var o in arrCountries)
            {
               string name = string.Empty;
               string capital = string.Empty;
               
               foreach (var p in o.AsObject())
               {
                  if (p.Key == "name")
                      name = (string) p.Value;
                  if (p.Key == "capital")
                     capital = (string) p.Value;
               }
               dictCountries.Add(name, capital);
            }
         }

         cmbCountries.Items.Clear();
         foreach (var c in dictCountries.Keys)
         {
            cmbCountries.Items.Add(c);
         }
      }

      private async void GetCities()
      {
         dictCountries.Clear();
         try
         {
            using (HttpClient client = new HttpClient())
            {
               var url = "https://countriesnow.space/api/v0.1/countries";
               string response = await client.GetStringAsync(url);
               // to do
               var node = JsonNode.Parse(response);
               var arrCountryAndCities = node["data"].AsArray();

               foreach (var o in arrCountryAndCities)
               {
                  string name = string.Empty;
                  List<string> cities = new List<string>();

                  foreach (var p in o.AsObject())
                  {
                     if (p.Key == "country")
                        name = (string)p.Value;
                     if (p.Key == "cities")
                     {
                        foreach (var city in p.Value.AsArray())
                        {
                           cities.Add((string)city);
                        }
                     }
                  }
                  dictCountryCities[name] = cities.ToArray();
               }
            }

            cmbCountries.Items.Clear();
            foreach (var c in dictCountries.Keys)
            {
               cmbCountries.Items.Add(c);
            }
         }
         catch
         {
            // to do
         }
      }

      private void addCapitalData(JsonNode node)
      {

         foreach (var p in node.AsObject())
         {
            dictCapitalData[p.Key] = $"{p.Value}";
         }
      }
      private async void GetCityData(string capital)
      {
         richTextBox1.Clear();
         dictCapitalData.Clear();

         try
         {
            using (HttpClient client = new HttpClient())
            {
               var url = $"https://api.openweathermap.org/data/2.5/weather?q={capital}&appid={weatherApiID}&units=metric";
               string response = await client.GetStringAsync(url);
               var node = JsonNode.Parse(response);

               richTextBox1.Text = richTextBox1.Text + $" City of: {capital}{Environment.NewLine}";
               addCapitalData(node["coord"]);
               addCapitalData(node["main"]);
               addCapitalData(node["wind"]);

               // to do whether node - it's an array
               //addCapitalData(node["weather"]);

               foreach (var el in dictCapitalData)
               {
                  richTextBox1.Text = richTextBox1.Text + $" {el.Key}:{el.Value} {Environment.NewLine}";
               }
            }
         }
         catch 
         {
            //to do
         }
      }

      private void InitializeCountries()
      {
         cmbCountries.Items.Clear();
         cmbCities.Items.Clear();
         GetCountries();
         GetCities();
      }

      private void btnClear_Click(object sender, EventArgs e)
      {
         richTextBox1.Clear();
      }

      private void cmbCountries_SelectedIndexChanged(object sender, EventArgs e)
      {
         cmbCities.Items.Clear();
         cmbCities.Text = string.Empty;
         var country = cmbCountries.Text;
         if (string.IsNullOrEmpty(country))
         {
            return;
         }
         var capital = dictCountries[country];
         richTextBox1.Text = richTextBox1.Text + $"country: {country} capital: {capital} {Environment.NewLine}";

         GetCityData(capital);

         cmbCities.Items.Clear();
         if (!string.IsNullOrEmpty(country))
         {
            // for Antarctida no cities
            if (dictCountryCities.ContainsKey(country))
            {
               var cities = dictCountryCities[country];
               if (null != cities && cities.Any())
               {
                  cmbCities.Items.AddRange(cities);
               }
            }
         }

      }

      private void btnGetWeather_Click(object sender, EventArgs e)
      {

      }

      private void cmbCities_SelectedIndexChanged(object sender, EventArgs e)
      {
         if (string.IsNullOrEmpty(cmbCities.Text))
         {
            return;
         }

         GetCityData(cmbCities.Text);
      }
   
   }
}

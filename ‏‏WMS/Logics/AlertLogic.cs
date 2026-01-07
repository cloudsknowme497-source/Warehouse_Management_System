using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WMS.Models;

namespace WMS.Logics
{
        public class AlertLogic
        {
            private const string AlertsFile = "Data/alerts.txt";
            private static int _alertCounter = 1;

            public void Add(string m)
            {
                var alert = new Alerts
                {
                    Id = _alertCounter++,
                    message = m,
                    CreatedAt = DateTime.Now
                };

                Save(alert);
            }

            private void Save(Alerts alert)
            {
                var line = $"{alert.Id}|{alert.message}|{alert.CreatedAt}";
                File.AppendAllText(AlertsFile, line + Environment.NewLine);
            }

            public List<Alerts> GetAll()
            {
                var alerts = new List<Alerts>();

                if (!File.Exists(AlertsFile))
                    return alerts;

                foreach (var line in File.ReadAllLines(AlertsFile))
                {
                    var p = line.Split('|');
                    alerts.Add(new Alerts
                    {
                        Id = int.Parse(p[0]),
                        message = p[1],
                        CreatedAt = DateTime.Parse(p[2])
                    });
                }

                return alerts;
            }

            public void Clear()
            {
                if (File.Exists(AlertsFile))
                    File.WriteAllText(AlertsFile, string.Empty);
            }
        }
}

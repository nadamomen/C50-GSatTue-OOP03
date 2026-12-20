using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP03
{
    internal class DeliveryCenter
    {
        Shipment[] shipments;
        int freepos = 0;
        int size = 20;
        private string centerName;
        Driver _driver;

        public string CenterName
        {
            get { return centerName; }
            set { centerName = value; }
        }
        public Driver driver
        {
            get
            {
                return _driver;
            }
            set
            {
                _driver = value;
            }

        }
        public DeliveryCenter()
        {
            shipments = new Shipment[size];
        }
        public bool AddShipment(Shipment newshipment)
        {
            if (freepos == size) return false;
            shipments[freepos] = newshipment;
            freepos++;
            return true;

        }
        public bool searchbytrackingcode(string TrackingCode)
        {
            for (int i = 0; i < size; i++)
            {
                if (shipments[i]._TrackingCode == TrackingCode) return true;
            }
            return false;
        }

        public bool RemoveShipment(string TrackingCode)
        {
            for (int i = 0; i < size; i++)
            {
                if (string.Equals( shipments[i]._TrackingCode , TrackingCode ,StringComparison.OrdinalIgnoreCase))
                {
                    shipments[i] = null;
                    return true;
                }
            }
            return false;
        }
        public void PrintAllShipments()
        {
            for (int i = 0; i < size; i++)
            {
                if (shipments[i] is null) continue;
                shipments[i].PrintShipment();
                Console.WriteLine();
            }
        }
        public string getthetrackcode(int i)
        {
            return shipments[i]._TrackingCode;
        }
        public void print(int i)
        {
            shipments[i].PrintShipment();
        }

        public Shipment this[int idx]
        {
            get
            {
                if (idx < freepos && !(shipments[idx] is null))
                    return shipments[idx];
                else return default;
            }
            set
            {
                if (idx < size)
                    shipments[idx] = value;
            }
        }
        public Shipment this[string trackingcode]
        {
            get
            {
                for (int i = 0; i < size; i++)
                {
                    if (shipments[i] is null) continue;
                    if (shipments[i]._TrackingCode == trackingcode) return shipments[i];
                }
                return default;
            }
        }

    }
}

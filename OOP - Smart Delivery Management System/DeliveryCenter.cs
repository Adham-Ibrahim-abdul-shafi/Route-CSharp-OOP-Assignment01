using System;
using System.Collections.Generic;
using System.Text;

namespace OOP___Smart_Delivery_Management_System
{
    internal struct DeliveryCenter
    {
        private int _firstIndexAvailable = 0;
        private const int _capasity = 10;
        private Shipment[] _shipments ;

        public DeliveryCenter()
        {
            _shipments = new Shipment[_capasity];
        }

        public Shipment this[int position]
        {
            get
            {
               if (0 <=  position && position < _firstIndexAvailable)
                    return _shipments[position];
                return default;
            }
            set
            {
                if (0 <= position && position < _firstIndexAvailable)
                {
                    _shipments[position] = value;
                }
            }
            
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < _firstIndexAvailable; i++)
                {
                    if(trackingCode == _shipments[i].TrackingCode)
                    {
                        return _shipments[i];
                    }
                }
                return default;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if(_firstIndexAvailable +1 < _capasity)
            {
                _shipments[_firstIndexAvailable++] = shipment;
                return true;
            }
            return false;
        }
    }
}

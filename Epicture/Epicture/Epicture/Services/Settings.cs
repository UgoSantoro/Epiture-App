using System;
using System.Collections.Generic;
using System.Text;

namespace Epicture.Services
{
    public class Settings
    {
        private bool is_connected = false;

        public bool Is_connected { get => is_connected; set => is_connected = value; }
    }
}

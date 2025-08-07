using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OilShop
{
    class DBconnection
    {
        public string MyConnection()
        {

            //DESKTOP-GEFUA62\SQLEXPRESS --SUNIL NEW
            //DESKTOP-NFB7HPQ\SQLEXPRESS --MINE
            //DESKTOP-I4LVONS\SQLEXPRESS1
            // string con = @"Data Source=DESKTOP-OVUO1QV\SQLEXPRESS;Initial Catalog=SDB;Integrated Security=True";
            // string con = @"Data Source=DESKTOP-NFB7HPQ\SQLEXPRESS;Initial Catalog=SDB;Integrated Security=True";
          string con = @"Data Source=.\SQLEXPRESS;Initial Catalog=SDB;Integrated Security=True";
            //string con = @"Data Source=192.168.10.50,1433;Initial Catalog=SDB;User Id=admin;Password=admin";
            //DESKTOP - EH5UKDB\SQLEXPRESS
            return con;
        }
    }
}

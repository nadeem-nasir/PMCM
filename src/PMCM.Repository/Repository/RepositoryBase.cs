using PMCM.Common.AppSettings;
using PMCM.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace PMCM.Repository.Repository
{
    public class RepositoryBase: IRepositoryBase
    {
        private ConnectionString _connectionString;

        public RepositoryBase(ConnectionString connectionString)
        {
            _connectionString = connectionString;
        }

        public string GetConnectionString
        {
            get { return _connectionString.GetConnectionString; }
        }
    }
}

# Deployment Guide for Neztam Web Application on IIS

## Prerequisites

1. **Windows Server 2016 or later**
2. **IIS 10.0 or later**
3. **.NET Hosting Bundle** (latest version)
   - Download from: https://dotnet.microsoft.com/download/dotnet
4. **SQL Server 2019 or later** (local or remote)
5. **Administrator access** to the server

## Installation Steps

### Step 1: Install .NET Hosting Bundle

1. Download the .NET Hosting Bundle from https://dotnet.microsoft.com/download/dotnet
2. Run the installer as Administrator
3. When prompted, restart IIS:
   ```powershell
   iisreset
   ```

### Step 2: Prepare the Application

1. **Publish the application** from your development machine:
   ```bash
   dotnet publish -c Release -o ./publish
   ```

2. **Copy files to server**:
   - Copy the `publish` folder to your server (e.g., `C:\Apps\neztamweb`)
   - Ensure the folder has appropriate permissions

### Step 3: Create SQL Server Database

1. **On your SQL Server machine**:
   - Open SQL Server Management Studio
   - Execute the script in `SQL/CreateDatabase.sql`
   - Execute the script in `SQL/SampleData.sql` (optional, for sample data)

2. **Create a SQL Server login** (if not using Windows Authentication):
   ```sql
   CREATE LOGIN [neztam_user] WITH PASSWORD = 'Strong$Password123';
   GO
   
   USE [NeztamDb];
   CREATE USER [neztam_user] FOR LOGIN [neztam_user];
   ALTER ROLE db_owner ADD MEMBER [neztam_user];
   GO
   ```

### Step 4: Configure IIS

1. **Open IIS Manager** (`inetmgr`)

2. **Create Application Pool**:
   - Right-click "Application Pools" → "Add Application Pool"
   - Name: `NeztamPool`
   - .NET CLR version: `No Managed Code` (important for .NET Core)
   - Managed pipeline mode: `Integrated`
   - Click OK

3. **Configure Application Pool Identity**:
   - Right-click the new pool → "Advanced Settings"
   - Set Identity to `ApplicationPoolIdentity` (default)
   - Click OK

4. **Create Website**:
   - Right-click "Sites" → "Add Website"
   - Site name: `Neztam`
   - Physical path: `C:\Apps\neztamweb`
   - Binding:
     - Type: `https`
     - IP: `All Unassigned`
     - Port: `443`
     - Host name: `yourdomain.com`
     - SSL Certificate: (select your certificate)
   - Application pool: `NeztamPool`
   - Click OK

5. **Configure Directory Permissions**:
   - Right-click the website folder → Properties → Security
   - Click "Edit" → "Add"
   - Type: `IIS AppPool\NeztamPool`
   - Click "Check Names" → OK
   - Grant `Modify` permissions
   - Click OK twice

### Step 5: Configure Application Settings

1. **Edit `appsettings.json`** in the published application:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=YOUR_SQL_SERVER;Database=NeztamDb;User Id=neztam_user;Password=Strong$Password123;Encrypt=true;TrustServerCertificate=false;"
     }
   }
   ```

2. **Secure sensitive data** (recommended):
   - Use Azure Key Vault or Windows Credential Manager
   - Never store passwords in appsettings.json for production

### Step 6: Configure HTTPS/SSL

1. **Obtain SSL Certificate**:
   - From Let's Encrypt (free): Use Certbot or win-acme
   - From a CA: Purchase and install

2. **Install Certificate in IIS**:
   - Open IIS Manager
   - Click the server name → "Server Certificates"
   - Import or create certificate

3. **Bind Certificate to Website**:
   - Select website → "Bindings"
   - Add HTTPS binding with your certificate

### Step 7: Test the Application

1. **Start the website**:
   - In IIS Manager, right-click website → "Start"

2. **Test in browser**:
   - Navigate to `https://yourdomain.com`
   - Verify the application loads
   - Test login functionality
   - Verify database connectivity

### Step 8: Configure Logging

1. **Enable Failed Request Tracing**:
   - Select website → "Failed Request Tracing Rules"
   - Configure for debugging if needed

2. **Check IIS Logs**:
   - Default location: `C:\inetpub\logs\LogFiles\W3SVC1`

3. **Application Logs**:
   - Configure in `appsettings.json`
   - Check Event Viewer for errors

## Troubleshooting

### Issue: 500 Error - Module List Invalid
**Solution**:
- Reinstall .NET Hosting Bundle
- Restart IIS: `iisreset`

### Issue: Connection String Errors
**Solution**:
- Verify SQL Server is accessible from IIS server
- Test connection: `telnet SQL_SERVER 1433`
- Check firewall rules

### Issue: Application Pool Identity Missing Permissions
**Solution**:
- Verify folder permissions (step 5)
- Restart Application Pool
- Check IIS logs for detailed errors

### Issue: HTTPS Not Working
**Solution**:
- Verify certificate is installed correctly
- Check binding configuration
- Review IIS logs

## Performance Optimization

1. **Application Pool Recycling**:
   - Right-click pool → "Recycling"
   - Set regular recycling schedule

2. **Static Content Compression**:
   - Select website → "Compression"
   - Enable static and dynamic compression

3. **Database Connection Pooling**:
   - Already configured in connection string
   - Monitor pool exhaustion in logs

4. **Request Filtering**:
   - Select website → "Request Filtering"
   - Configure file extensions allowed

## Security Hardening

1. **Remove HTTP Binding**:
   - Only use HTTPS

2. **Configure Security Headers**:
   - Add in web.config or application code
   - X-Frame-Options, Content-Security-Policy, etc.

3. **Disable Directory Browsing**:
   - Select website → "Directory Browsing" → "Disable"

4. **Configure Authentication**:
   - Select website → "Authentication"
   - Disable anonymous if needed

5. **Regular Updates**:
   - Keep Windows, IIS, .NET, and SQL Server updated
   - Monitor security advisories

## Backup and Recovery

1. **Backup Website Files**:
   ```powershell
   robocopy C:\Apps\neztamweb D:\Backups\neztamweb /MIR
   ```

2. **Backup IIS Configuration**:
   ```powershell
   iisbackup.exe backup BackupName
   ```

3. **Backup Database**:
   - Use SQL Server Management Studio
   - Schedule regular backups

## Monitoring and Maintenance

1. **Monitor Application Health**:
   - Check Event Viewer regularly
   - Review IIS logs for errors
   - Monitor resource usage

2. **Database Maintenance**:
   - Schedule index maintenance
   - Monitor table sizes
   - Review query performance

3. **Security Updates**:
   - Apply Windows updates regularly
   - Monitor .NET security advisories
   - Update dependencies

## Support and Additional Resources

- [ASP.NET Core on IIS](https://docs.microsoft.com/en-us/aspnet/core/host-and-deploy/iis/)
- [IIS Documentation](https://docs.microsoft.com/en-us/iis/)
- [SQL Server Documentation](https://docs.microsoft.com/en-us/sql/)
- [ASP.NET Core Deployment](https://docs.microsoft.com/en-us/aspnet/core/deployment/)

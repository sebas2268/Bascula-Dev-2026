# Configuration Guide - Test vs Production

## Environment Configurations

This project includes two configuration files:

### 1. **App.config** (Current - TEST/DEV Environment)
- **SAP Server:** `alpodev.grupoalumina.com.co:50000`
- **Database:** `GAB2B\MSSQLSERVER32`
- **Purpose:** Development and testing

### 2. **App.config.PRODUCTION** (Production Environment)
- **SAP Server:** `alpoprd.grupoalumina.com.co:50000`
- **Database:** `GAB2B\MSSQLSERVER32`
- **Purpose:** Production deployment

---

## How to Switch to Production

### Option A: Manual Replacement
1. **Backup current config:**
   ```
   copy App.config App.config.TEST
   ```

2. **Replace with production config:**
   ```
   copy App.config.PRODUCTION App.config
   ```

3. **Verify settings** in the new `App.config`

### Option B: Build Configuration (Recommended)
1. Configure Visual Studio build configurations
2. Use Web.config transformations
3. Automate environment switching

---

## Key Differences

| Setting | TEST (App.config) | PRODUCTION (App.config.PRODUCTION) |
|---------|-------------------|-------------------------------------|
| **SAP Endpoint 1** | http://**alpodev**.grupoalumina.com.co:50000 | http://**alpoprd**.grupoalumina.com.co:50000 |
| **SAP Endpoint 2** | http://**alpodev**.grupoalumina.com.co:50000 | http://**alpoprd**.grupoalumina.com.co:50000 |
| **Database Server** | GAB2B\MSSQLSERVER32 | GAB2B\MSSQLSERVER32 |
| **Database Name** | bd_plc | bd_plc |

---

## Testing Connectivity

After switching to production:

1. **Test SAP Connection:**
   - Open application
   - Check SAP indicator (should be green)
   - Use "Configuración > Configuración del SAP > PROBAR"

2. **Test Database:**
   - Verify application starts without errors
   - Check log files in `c:\AplicacionBascula\`

---

## Important Notes

⚠️ **NEVER commit passwords** to version control
⚠️ **Always backup** configurations before making changes
⚠️ **Test thoroughly** in UAT before production deployment
✅ **Keep separate configs** for each environment
✅ **Document changes** in this file

---

## Version History

- **2026-08-12:** Initial configuration documentation created
  - Test environment: alpodev.grupoalumina.com.co
  - Production environment: alpoprd.grupoalumina.com.co

---

## Troubleshooting

**If SAP connection fails:**
- Verify server name is correct (alpodev vs alpoprd)
- Check network connectivity to SAP server
- Confirm port 50000 is open
- Validate credentials in configuration UI

**If database connection fails:**
- Verify SQL Server instance is running
- Check database name exists
- Confirm user credentials have proper permissions
- Review connection string syntax

---

## Contact

For configuration support, contact your system administrator or IT department.

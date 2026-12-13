#Requires -RunAsAdministrator
<#
  Ejecutar SOLO en la PC que funciona como servidor de base de datos.
  1. Abre el puerto 1433 únicamente para la red privada de Tailscale.
  2. Crea (o actualiza) el usuario colmado_dev con permisos solo sobre ColmadoPOS.
  La clave se escribe al ejecutar: no queda guardada en ningún archivo.
#>
$ErrorActionPreference = 'Stop'

$segura = Read-Host 'Escribe la clave para el usuario colmado_dev (mínimo 10 caracteres, con mayúsculas y números)' -AsSecureString
$clave = (New-Object System.Net.NetworkCredential('', $segura)).Password
if ($clave.Length -lt 10) { throw 'La clave debe tener al menos 10 caracteres.' }

$regla = 'SQL Server ColmadoPOS (solo Tailscale)'
if (-not (Get-NetFirewallRule -DisplayName $regla -ErrorAction SilentlyContinue)) {
    New-NetFirewallRule -DisplayName $regla -Direction Inbound -Action Allow -Protocol TCP `
        -LocalPort 1433 -RemoteAddress 100.64.0.0/10 | Out-Null
}
Write-Host 'Firewall listo.'

$conexion = New-Object System.Data.SqlClient.SqlConnection('Server=localhost;Database=ColmadoPOS;Integrated Security=True')
$conexion.Open()
try {
    $comando = $conexion.CreateCommand()
    $comando.CommandText = @'
DECLARE @accion nvarchar(10) = CASE WHEN SUSER_ID(N'colmado_dev') IS NULL THEN N'CREATE' ELSE N'ALTER' END;
DECLARE @sql nvarchar(max) = @accion + N' LOGIN colmado_dev WITH PASSWORD = ' + QUOTENAME(@clave, '''');
EXEC (@sql);
IF USER_ID(N'colmado_dev') IS NULL CREATE USER colmado_dev FOR LOGIN colmado_dev;
ALTER ROLE db_owner ADD MEMBER colmado_dev;
'@
    [void]$comando.Parameters.AddWithValue('@clave', $clave)
    [void]$comando.ExecuteNonQuery()
}
finally { $conexion.Close() }
Write-Host 'Usuario colmado_dev listo.'

$tailscale = 'C:\Program Files\Tailscale\tailscale.exe'
if (Test-Path $tailscale) {
    Write-Host 'IP de Tailscale de este servidor (la que usan tus compañeros):'
    & $tailscale ip -4
}

using AkFacturacionAPI.Models;

namespace AkFacturacionAPI.DTOs
{
    public class ServiceResponses
    {
        public class GeneralResponse
        {
            public bool Success { get; set; }
            public string Message { get; set; }

            public GeneralResponse(bool success, string message)
            {
                Success = success;
                Message = message;
            }
        }

        public class LoginResponse
        {
            public bool Success { get; set; }
            public string Token { get; set; }
            public string Message { get; set; }

            public LoginResponse(bool success, string token, string message)
            {
                Success = success;
                Token = token;
                Message = message;
            }
        }

        public class UserListResponse
        {
            public bool Success { get; set; }
            public string Message { get; set; }
            public List<UserDTO> Users { get; set; }

            public UserListResponse(bool success, string message, List<UserDTO> users)
            {
                Success = success;
                Message = message;
                Users = users;
            }
        }

        public class UserTypeListResponse
        {
            public bool Success { get; set; }
            public string Message { get; set; }
            public List<UserTypeWithPermissionsDTO> Users { get; set; }

            public UserTypeListResponse(bool success, string message, List<UserTypeWithPermissionsDTO> users)
            {
                Success = success;
                Message = message;
                Users = users;
            }
        }

        public class ParameterResponse
        {
            public List<ParameterDTO> Parameters { get; set; }
            public List<MenuItemDTO> SystemScreens { get; set; }
        }

        public class ClienteListResponse
        {
            public bool Success { get; set; }
            public string Message { get; set; }
            public List<ClienteDTO> Clientes { get; set; }

            public ClienteListResponse(bool success, string message, List<ClienteDTO> cliente)
            {
                Success = success;
                Message = message;
                Clientes = cliente;
            }
        }
        
        public class ProspectoListResponse
        {
            public bool Success { get; set; }
            public string Message { get; set; }
            public List<ProspectoDTO> Prospectos { get; set; }

            public ProspectoListResponse(bool success, string message, List<ProspectoDTO> prospecto)
            {
                Success = success;
                Message = message;
                Prospectos = prospecto;
            }
        }
        
        public class CatalogoSATListResponse
        {
            public bool Success { get; set; }
            public string Message { get; set; }
            public List<CatalogoSATDTO> Catalogo { get; set; }

            public CatalogoSATListResponse(bool success, string message, List<CatalogoSATDTO> catalogo)
            {
                Success = success;
                Message = message;
                Catalogo = catalogo;
            }
        }
        
        public class RegimenFiscalUsoCFDiListResponse
        {
            public bool Success { get; set; }
            public string Message { get; set; }
            public List<RegimenFiscalUsoCFDiDTO> RegimenFiscalUsoCFDi { get; set; }

            public RegimenFiscalUsoCFDiListResponse(bool success, string message, List<RegimenFiscalUsoCFDiDTO> rfucfdi)
            {
                Success = success;
                Message = message;
                RegimenFiscalUsoCFDi = rfucfdi;
            }
        }
        
        public class UsosCFDiListResponse
        {
            public bool Success { get; set; }
            public string Message { get; set; }
            public List<UsoCDFiDTO> UsosCFDi { get; set; }

            public UsosCFDiListResponse(bool success, string message, List<UsoCDFiDTO> usoscfdi)
            {
                Success = success;
                Message = message;
                UsosCFDi = usoscfdi;
            }
        }
        
        public class RegimenFiscalListResponse
        {
            public bool Success { get; set; }
            public string Message { get; set; }
            public List<RegimenFiscalDTO> RegimenFiscal { get; set; }

            public RegimenFiscalListResponse(bool success, string message, List<RegimenFiscalDTO> regimenfiscal)
            {
                Success = success;
                Message = message;
                RegimenFiscal = regimenfiscal;
            }
        }
        
        public class FacturaClienteListResponse
        {
            public bool Success { get; set; }
            public string Message { get; set; }
            public List<FacturaClienteDTO> Facturas { get; set; }

            public FacturaClienteListResponse(bool success, string message, List<FacturaClienteDTO> facturas)
            {
                Success = success;
                Message = message;
                Facturas = facturas;
            }
        }

        public class FacturaPagoListResponse
        {
            public bool Success { get; set; }
            public string Message { get; set; }
            public List<FacturaPagoDTO> Pagos { get; set; }

            public FacturaPagoListResponse(bool success, string message, List<FacturaPagoDTO> pagos)
            {
                Success = success;
                Message = message;
                Pagos = pagos;
            }
        }
        
        public class FacturaListResponse
        {
            public bool Success { get; set; }
            public string Message { get; set; }
            public List<CfdiDTO> Cfdis { get; set; }

            public FacturaListResponse(bool success, string message, List<CfdiDTO> cfdis)
            {
                Success = success;
                Message = message;
                Cfdis = cfdis;
            }
        }


    }
}
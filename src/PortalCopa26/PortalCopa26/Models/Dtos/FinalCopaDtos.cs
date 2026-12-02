namespace PortalCopa26.Models.Dtos;

/// <summary>Página Final: disputa do 3º lugar, Final e o campeão, se a Final já tiver vencedor.</summary>
public sealed record FinalCopaDto(JogoMataMataDto TerceiroLugar, JogoMataMataDto Final, CampeaoDto? Campeao);

/// <summary>Campeão da Copa do Mundo FIFA 2026. <see cref="TitulosMundiais"/> já inclui o título de 2026.</summary>
public sealed record CampeaoDto(string Nome, string CodigoFifa, int TitulosMundiais);

> [English](README.md) | Português

# ChessMoves

Aplicativo desktop que mostra para onde cada peça de xadrez pode se mover em um tabuleiro vazio.

![Janela principal do ChessMoves](screenshots/main-window.png)

## Funcionalidades

- As seis peças, brancas ou pretas
- Clique em uma casa para posicionar a peça e destacar seus movimentos
- O peão avança uma casa, ou duas a partir da fileira inicial

Capturas, roque e *en passant* estão fora do escopo.

## Tecnologias

C#, .NET 10, Avalonia 12, CommunityToolkit.Mvvm e xUnit.

## Como executar

Testado no Ubuntu 26.04.

```bash
sudo apt install dotnet-sdk-10.0 libx11-6 libice6 libsm6 libfontconfig1
git clone https://github.com/maurlio/ChessMoves.Avalonia.git
cd ChessMoves.Avalonia
dotnet run --project src/ChessMoves.App
```

## Testes

```bash
dotnet test
```

## Estrutura do projeto

```text
src/
  ChessMoves.Domain/   Tabuleiro, peças e regras de movimento
  ChessMoves.App/      Interface em Avalonia (MVVM)
tests/                 Testes do domínio e do view model
```

O domínio não depende da interface. As casas são representadas por um bitboard de 64 bits, e todos os movimentos são pré-calculados na inicialização.

## Licença

Distribuído sob a licença MIT. Veja o arquivo `LICENSE`.

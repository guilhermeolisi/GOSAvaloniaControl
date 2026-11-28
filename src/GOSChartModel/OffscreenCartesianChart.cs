using LiveChartsCore;
using LiveChartsCore.Kernel;
using LiveChartsCore.Kernel.Sketches;
using LiveChartsCore.Measure;

namespace GOSAvaloniaControls;

/// <summary>
/// Pedido de um grafico cartesiano desenhado fora da tela, com eixos, secoes e elementos visuais ja montados por quem
/// chama (E166: o grafico de varias amostras do agente MCP). Diferente do <c>RenderCartesianChartPng</c>, que fixa um eixo
/// por lado com o estilo do laudo, aqui o chamador decide os eixos (sem numeros no y, rotuladores proprios) e o
/// <see cref="GOSChartsBusiness"/> so poe o fundo branco, a moldura, o titulo e a legenda no estilo da exportacao.
/// </summary>
/// <param name="Series">As series, na ordem de desenho.</param>
/// <param name="XAxes">Eixos x prontos; vazio usa um eixo padrao do LiveCharts.</param>
/// <param name="YAxes">Eixos y prontos; vazio usa um eixo padrao do LiveCharts.</param>
/// <param name="Width">Largura em pixels.</param>
/// <param name="Height">Altura em pixels.</param>
public sealed record OffscreenCartesianChart(
    IReadOnlyList<ISeries> Series,
    IReadOnlyList<ICartesianAxis> XAxes,
    IReadOnlyList<ICartesianAxis> YAxes,
    int Width,
    int Height)
{
    /// <summary>Titulo no topo; vazio ou nulo, sem titulo.</summary>
    public string? Title { get; init; }

    /// <summary>Posicao da legenda; <see cref="LegendPosition.Hidden"/> a esconde.</summary>
    public LegendPosition Legend { get; init; } = LegendPosition.Hidden;

    /// <summary>Secoes (faixas e linhas de referencia) desenhadas atras das series.</summary>
    public IReadOnlyList<CoreSection> Sections { get; init; } = [];

    /// <summary>Elementos visuais (rotulos soltos) desenhados por cima.</summary>
    public IReadOnlyList<IChartElement> VisualElements { get; init; } = [];

    /// <summary>Multiplica o texto do titulo e da legenda, como no laudo (E118).</summary>
    public double TextScale { get; init; } = 1;
}

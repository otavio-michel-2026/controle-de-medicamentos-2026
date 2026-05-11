using System;
using ControleDeMedicamentos.ConsoleApp.Compartilhado;
using ControleDeMedicamentos.ConsoleApp.Compartilhado.ModuloBase;
using ControleDeMedicamentos.ConsoleApp.Dominio;

namespace ControleDeMedicamentos.ConsoleApp.Infraestrutura;

public class RepositorioPaciente : RepositorioBase<Paciente>
{
    public RepositorioPaciente(ContextoJson contexto) : base(contexto) { }
    protected override List<Paciente> CarregarRegistros()
    {
        return contexto.Pacientes;
    }
}
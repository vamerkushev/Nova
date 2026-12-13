using Nova.Ast;
using Nova.Semantics.Passes;

namespace Nova.Semantics;

public static class SemanticAnalyzer
{
    public static void Analyze(Program program)
    {
        DeclarationPass declarations = new();
        program.Accept(declarations);

        program.Accept(new ResolveTypesPass(declarations.Globals, declarations.Functions));

        program.Accept(new CheckRulesPass(declarations.Functions));
    }
}
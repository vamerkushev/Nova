using Nova.Ast;

namespace Nova.Semantics;

public static class SemanticAnalyzer
{
    public static void Analyze(Program program)
    {
        DeclarationPass declarations = new();
        program.Accept(declarations);
        program.Accept(new TypeCheckingPass(declarations.Globals, declarations.Functions));
    }
}
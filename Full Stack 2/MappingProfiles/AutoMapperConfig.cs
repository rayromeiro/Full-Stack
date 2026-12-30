using AutoMapper;
using Full_Stack_2.Models;
using Full_Stack_2.Models.ViewModels;

namespace Full_Stack_2.MappingProfiles;

public class AutoMapperConfig : Profile
{
    public AutoMapperConfig()
    {
        CreateMap<Aluno, AlunoViewModel>().ReverseMap();
        CreateMap<Livro, LivroViewModel>().ReverseMap();
        CreateMap<Emprestimo, EmprestimoViewModel>()
            .ForMember(dest => dest.NomeAluno, opt => opt.MapFrom(src => src.Aluno.Nome))
            .ForMember(dest => dest.TituloLivro, opt => opt.MapFrom(src => src.Livro.Titulo))
            .ForMember(dest => dest.QuantidadeDisponivel, opt => opt.MapFrom(src => src.Livro.QuantidadeDisponivel));
        CreateMap<EmprestimoViewModel, Emprestimo>();
    }
}

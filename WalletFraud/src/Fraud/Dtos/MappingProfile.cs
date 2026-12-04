using AutoMapper;
using FluentNHibernate.Automapping;
using Fraud.Entities;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Fraud.Dtos
    
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Entité -> DTO (pour les réponses)
            CreateMap<Regle, RegleDto>();
            CreateMap<Alerte, AlerteDto>();

            // DTO -> Entité (pour les créations / modifications)
            CreateMap<SaveRegleDto, Regle>();          // l'Id n'est pas dans le DTO : il n'est jamais écrasé
            CreateMap<TraiterAlerteDto, Alerte>();     // ne modifie que Statut et Commentaire
        }
    }
}

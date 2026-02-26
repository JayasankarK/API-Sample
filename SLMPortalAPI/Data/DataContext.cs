using Microsoft.EntityFrameworkCore;
using SLMPortalAPI.Models;

namespace SLMPortalAPI.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options) { }

        public virtual DbSet<SLANumber> SLANumbers { get; set; }
        public virtual DbSet<MARSRelatedData> MARSRelatedData { get; set; }
        public virtual DbSet<CreatedSLA> CreatedSLAs { get; set; }
        public virtual DbSet<SLA> SLAs { get; set; }
        public virtual DbSet<Person> Persons { get; set; }
        public virtual DbSet<SLACustomer> SlaCustomers { get; set; }
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Local> Locals { get; set; }
        public virtual DbSet<FunctionUser> FunctionUsers { get; set; }
        public virtual DbSet<CC> BAs { get; set; }
        public virtual DbSet<CC> LEs { get; set; }
        public virtual DbSet<Contractor> Contractors { get; set; }
        public virtual DbSet<MARS> MARSs { get; set; }
        public virtual DbSet<SLAType> SLATypes { get; set; }
        public virtual DbSet<Parameter> Parameters { get; set; }
        public virtual DbSet<ObjectProperty> ObjectProperties { get; set; }
        public virtual DbSet<ITSC> ITSCs { get; set; }
        public virtual DbSet<PropertyValue> PropertyValues { get; set; }
        public virtual DbSet<CostSplit> CostSplits { get; set; }
        public virtual DbSet<IdValue> IdValues { get; set; }
        public virtual DbSet<SLAShort> SLAShorts { get; set; }
        public virtual DbSet<SLATemplate> SLATemplates { get; set; }
        public virtual DbSet<ObjectPropertyValue> ObjectPropertyValues { get; set; }
        public virtual DbSet<FullCostSplit> FullCostSplits { get; set; }
        public virtual DbSet<LEandBA> LEandBAs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.UseCollation("Latin1_General_CI_AS");
            modelBuilder.Entity<SLA>()
                .ToTable(tb => tb.HasTrigger("SomeTrigger"));
            modelBuilder.Entity<Person>()
                .ToTable(tb => tb.HasTrigger("SomeTrigger"));
            modelBuilder.Entity<SLA>(entity =>
            {
                //entity.HasNoKey();

                entity.ToTable("SLA");

                entity.HasIndex(e => new { e.Id, e.IdMaster }, "ID");

                entity.HasIndex(e => e.IdMaster, "ID_Master");

                entity.HasIndex(e => e.BuId, "SLA_BU_ID");

                entity.HasIndex(e => e.Coordinator, "SLA_Coordinator");

                entity.HasIndex(e => new { e.IdType, e.Id }, "SLA_IDType");

                entity.HasIndex(e => new { e.IdFollowUp, e.Id }, "SLA_ID_FollowUp");

                entity.HasIndex(e => e.IdType, "SLA_ID_Type");

                entity.HasIndex(e => e.PoolId, "SLA_PoolID");

                entity.HasIndex(e => new { e.PropReportable, e.Type }, "SLA_Prop_Reportable_Type");

                entity.HasIndex(e => new { e.PropReportable, e.Tid, e.Type }, "SLA_ReportableTIDType");

                entity.HasIndex(e => e.Tid, "SLA_TID");

                entity.HasIndex(e => new { e.Tid, e.IdSg }, "SLA_TID_IDSG");

                entity.HasIndex(e => new { e.Tid, e.Type }, "SLA_TID_TYPE_2");

                entity.HasIndex(e => new { e.Tid, e.Type }, "SLA_TID_Type");

                entity.HasIndex(e => e.Type, "SLA_Type");

                entity.HasIndex(e => new { e.Type, e.Number }, "SLA_TypeNumber");

                entity.HasIndex(e => e.Type, "SLA_Type_ID");

                entity.HasIndex(e => new { e.Tid, e.IdSg }, "TID_IDSG");

                entity.HasIndex(e => new { e.Tid, e.IdType }, "TID_IDTYPE");

                entity.HasIndex(e => new { e.Version, e.Tid, e.Id, e.IdMaster, e.Type, e.StatusId, e.EamIdent, e.PropReportable, e.IdType, e.Number, e.Coordinator, e.IdLe, e.BuId, e.PoolId, e.Description, e.Location }, "_dta_index_SLA_5_1342731936__K13_K9_K1_K2_K10_K15_K52_K72_K7_K11_K8_K4_K92_K87_K12_K48_21_44_84_85_94_95");

                entity.HasIndex(e => new { e.StatusId, e.Type, e.Id }, "_dta_index_SLA_5_1342731936__K15_K10_K1_17_52_81_82");

                entity.HasIndex(e => e.Id, "_dta_index_SLA_5_1342731936__K1D_85");

                entity.HasIndex(e => new { e.Id, e.EamIdent, e.StatusId, e.Tid, e.IdMaster, e.Type, e.Version, e.PropReportable, e.IdType, e.BuId, e.PoolId, e.Description, e.Location, e.Begin }, "_dta_index_SLA_5_1342731936__K1_K52_K15_K9_K2_K10_K13_K72_K7_K92_K87_K12_K48_K21_11_44_84_85_94_95");

                entity.HasIndex(e => new { e.Begin, e.IdMaster, e.Id, e.StatusId }, "_dta_index_SLA_5_1342731936__K21_K2_K1_K15_10_11_13");

                entity.HasIndex(e => new { e.IdMaster, e.Id, e.IdLe, e.IdType, e.Type, e.BuId, e.StatusId }, "_dta_index_SLA_5_1342731936__K2_K1_K4_K7_K10_K92_K15_5_11_12_13_44_50_52_84_85_95");

                entity.HasIndex(e => new { e.IdType, e.Id, e.IdMaster, e.IdLe, e.BuId, e.StatusId }, "_dta_index_SLA_5_1342731936__K7_K1_K2_K4_K92_K15_5_10_11_12_13_44_47_50_52_84_85_93_95");

                //entity.HasIndex(e => new { e.Tid, e.IdSg, e.Id, e.Description, e.EamIdent, e.IdMaster, e.Type, e.CreatedById, e.ModifiedById }, "_dta_index_SLA_5_1342731936__K9_K3_K1_K12_K52_K2_K10_K79_K81");
                entity.HasIndex(e => new { e.Tid, e.IdSg, e.Id, e.Description, e.EamIdent, e.IdMaster, e.Type, e.ModifiedById }, "_dta_index_SLA_5_1342731936__K9_K3_K1_K12_K52_K2_K10_K79_K81");

                entity.HasIndex(e => e.Type, "_dta_index_SLA_5_1847065716__K10_1");

                entity.HasIndex(e => new { e.Type, e.Version, e.StatusId, e.Id, e.IdMaster, e.IdType, e.BuId, e.EamIdent }, "_dta_index_SLA_5_1847065716__K10_K13_K15_K1_K2_K7_K92_K52_11_12");

                entity.HasIndex(e => e.Id, "_dta_index_SLA_5_1847065716__K1_2_7_92");

                entity.HasIndex(e => e.Id, "_dta_index_SLA_5_1847065716__K1_84");

                entity.HasIndex(e => new { e.Id, e.Type, e.IdMaster, e.StatusId, e.PropReportable, e.PropSendMails }, "_dta_index_SLA_5_1847065716__K1_K10_K2_K15_K72_K71_11");

                //entity.HasIndex(e => new { e.Id, e.Description, e.Type, e.IdMaster, e.IdType, e.Tid, e.IdLe, e.IdContractor, e.BuId, e.CreatedById, e.ModifiedById, e.Duration, e.Version, e.StatusId, e.CreatedAt, e.ModifiedAt }, "_dta_index_SLA_5_1847065716__K1_K12_K10_K2_K7_K9_K4_K5_K92_K79_K81_K24_K13_K15_K80_K82_3_11_17_21_23_44_45_47_49_50_52_85_86_88");
                entity.HasIndex(e => new { e.Id, e.Description, e.Type, e.IdMaster, e.IdType, e.Tid, e.IdLe, e.IdContractor, e.BuId, e.ModifiedById, e.Duration, e.Version, e.StatusId, e.ModifiedAt }, "_dta_index_SLA_5_1847065716__K1_K12_K10_K2_K7_K9_K4_K5_K92_K79_K81_K24_K13_K15_K80_K82_3_11_17_21_23_44_45_47_49_50_52_85_86_88");

                entity.HasIndex(e => new { e.Id, e.PropReportable }, "_dta_index_SLA_5_1847065716__K1_K72");

                entity.HasIndex(e => new { e.IdType, e.Id, e.IdMaster, e.Tid, e.Type, e.BuId, e.StatusId }, "_dta_index_SLA_5_1847065716__K7_K1_K2_K9_K10_K92_K15_56");

                entity.HasIndex(e => new { e.Tid, e.Type, e.Id, e.IdMaster, e.IdType, e.BuId }, "_dta_index_SLA_5_1847065716__K9_K10_K1_K2_K7_K92");

                //entity.HasIndex(e => new { e.Tid, e.Id, e.IdMaster, e.IdType, e.IdLe, e.IdContractor, e.BuId, e.CreatedById, e.ModifiedById, e.Description, e.Duration, e.Version, e.StatusId, e.CreatedAt, e.ModifiedAt, e.Begin }, "_dta_index_SLA_5_1847065716__K9_K1_K2_K7_K4_K5_K92_K79_K81_K12_K24_K13_K15_K80_K82_K21_3_10_11_17_23_44_45_47_49_50_52_85_86_88");
                entity.HasIndex(e => new { e.Tid, e.Id, e.IdMaster, e.IdType, e.IdLe, e.IdContractor, e.BuId, e.ModifiedById, e.Description, e.Duration, e.Version, e.StatusId, e.ModifiedAt, e.Begin }, "_dta_index_SLA_5_1847065716__K9_K1_K2_K7_K4_K5_K92_K79_K81_K12_K24_K13_K15_K80_K82_K21_3_10_11_17_23_44_45_47_49_50_52_85_86_88");

                entity.HasIndex(e => e.Id, "_dta_index_SLA_5_673489528__K1");

                entity.HasIndex(e => e.Id, "_dta_index_SLA_5_673489528__K1_21");

                entity.HasIndex(e => new { e.Tid, e.Id, e.IdMaster, e.StatusId, e.IdType }, "_dta_index_SLA_5_673489528__K9_K1_K2_K15_K7_10_11");

                entity.HasIndex(e => new { e.EamIdent, e.Id }, "_dta_index_SLA_c_5_1847065716__K52_K1")
                    .IsClustered();

                entity.Property(e => e.ApplicationFrom).HasColumnType("datetime");

                entity.Property(e => e.ApplicationType)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.ApplicationUntil).HasColumnType("datetime");

                entity.Property(e => e.Begin).HasColumnType("datetime");

                entity.Property(e => e.BeginAfterOrder).HasDefaultValueSql("((0))");

                entity.Property(e => e.BioArea).HasColumnName("BIO_Area");

                entity.Property(e => e.Bu)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("BU");

                entity.Property(e => e.BuId).HasColumnName("BU_ID");

                entity.Property(e => e.Cat4Id)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("CAT4_ID");

                entity.Property(e => e.Cat4Status)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("CAT4_Status");

                entity.Property(e => e.Cat4Type)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("CAT4_Type");

                entity.Property(e => e.Comments).HasColumnType("text");

                entity.Property(e => e.CommentsPlain)
                    .HasColumnType("text")
                    .HasColumnName("Comments_Plain");

                entity.Property(e => e.ContVolumeOverview)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.ContractNumber)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.ContractNumberChecked).HasColumnName("ContractNumber_Checked");

                entity.Property(e => e.ContractType)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                //entity.Property(e => e.CreatedAt)
                //    .HasColumnType("datetime")
                //    .HasDefaultValueSql("(getdate())");

                //entity.Property(e => e.CreatedById).HasColumnName("CreatedBy_ID");

                entity.Property(e => e.CriteriaBundleId).HasColumnName("CriteriaBundle_ID");

                entity.Property(e => e.Description)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Duration)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.DurationComment)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.EamIdent)
                    .HasMaxLength(500)
                    .IsUnicode(false)
                    .HasColumnName("EAM_Ident");

                entity.Property(e => e.End).HasColumnType("datetime");

                entity.Property(e => e.ExternalComments).HasColumnType("text");

                entity.Property(e => e.ExternalCommentsPlain)
                    .HasColumnType("text")
                    .HasColumnName("ExternalComments_Plain");

                entity.Property(e => e.ExternalDoneAt).HasColumnType("datetime");

                entity.Property(e => e.FinalMessage)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.FinanceAccountable).HasColumnName("Finance_Accountable");

                entity.Property(e => e.FinanceAccounted)
                    .HasColumnType("datetime")
                    .HasColumnName("Finance_Accounted");

                entity.Property(e => e.FinanceAccountingType)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("Finance_AccountingType");

                entity.Property(e => e.FinanceBillingInfo)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("Finance_BillingInfo");

                entity.Property(e => e.Id)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("ID");

                entity.Property(e => e.IdContractor).HasColumnName("ID_Contractor");

                entity.Property(e => e.IdFollowUp).HasColumnName("ID_FollowUp");

                entity.Property(e => e.IdLe).HasColumnName("ID_LE");

                entity.Property(e => e.IdMaster).HasColumnName("ID_Master");

                entity.Property(e => e.IdSg)
                    .HasColumnName("ID_SG")
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.IdTransferredTo).HasColumnName("ID_TransferredTo");

                entity.Property(e => e.IdType).HasColumnName("ID_Type");

                entity.Property(e => e.InfrastructureId)
                    .HasColumnName("Infrastructure_ID")
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.InvoicingInterval).HasDefaultValueSql("((1))");

                entity.Property(e => e.Keywords)
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.Property(e => e.Kilv)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("KILV");

                entity.Property(e => e.Location)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.ModifiedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.ModifiedById).HasColumnName("ModifiedBy_ID");

                entity.Property(e => e.NotInVsa)
                    .HasMaxLength(25)
                    .IsUnicode(false)
                    .HasColumnName("notInVSA");

                entity.Property(e => e.Number)
                    .IsRequired()
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.OldBu)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("OLD_BU");

                entity.Property(e => e.OrderNumber)
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.OrderNumberRequired).HasDefaultValueSql("((0))");

                entity.Property(e => e.Partner)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.PoolId).HasColumnName("Pool_ID");

                entity.Property(e => e.PricePerYear).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.PriceReduction).HasDefaultValueSql("((0))");

                entity.Property(e => e.Probability)
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.ProcessAssignment)
                    .HasColumnType("datetime")
                    .HasColumnName("Process_Assignment");

                entity.Property(e => e.ProcessBidAt)
                    .HasColumnType("datetime")
                    .HasColumnName("Process_BidAt");

                entity.Property(e => e.ProcessCreationStarted)
                    .HasColumnType("datetime")
                    .HasColumnName("Process_CreationStarted");

                entity.Property(e => e.ProcessDraftDeliveredAt)
                    .HasColumnType("datetime")
                    .HasColumnName("Process_DraftDeliveredAt");

                entity.Property(e => e.ProcessFinalQs)
                    .HasColumnType("datetime")
                    .HasColumnName("Process_FinalQS");

                entity.Property(e => e.ProcessInfoMaintSent)
                    .HasColumnType("datetime")
                    .HasColumnName("Process_InfoMaintSent");

                entity.Property(e => e.ProcessInfoMs)
                    .HasColumnType("datetime")
                    .HasColumnName("Process_InfoMS");

                entity.Property(e => e.ProcessOrderedAt)
                    .HasColumnType("datetime")
                    .HasColumnName("Process_OrderedAt");

                entity.Property(e => e.ProcessReceiptMs)
                    .HasColumnType("datetime")
                    .HasColumnName("Process_ReceiptMS");

                entity.Property(e => e.ProcessRequestedAt)
                    .HasColumnType("datetime")
                    .HasColumnName("Process_RequestedAt");

                entity.Property(e => e.ProcessRequestedFor)
                    .HasColumnType("datetime")
                    .HasColumnName("Process_RequestedFor");

                entity.Property(e => e.ProcessRoughDraft)
                    .HasColumnType("datetime")
                    .HasColumnName("Process_RoughDraft");

                entity.Property(e => e.ProcessSubmittedForSignature)
                    .HasColumnType("datetime")
                    .HasColumnName("Process_SubmittedForSignature");

                entity.Property(e => e.ProcessSwMtcInfoSentAt)
                    .HasColumnType("datetime")
                    .HasColumnName("Process_SwMtcInfoSentAt");

                entity.Property(e => e.ProcessSwMtcInfoSentBy).HasColumnName("Process_SwMtcInfoSentBy");

                entity.Property(e => e.ProcessSwMtcQsat)
                    .HasColumnType("datetime")
                    .HasColumnName("Process_SwMtcQSAt");

                entity.Property(e => e.ProcessSwMtcQsby).HasColumnName("Process_SwMtcQSBy");

                entity.Property(e => e.ProcessValidityPeriod)
                    .HasColumnType("datetime")
                    .HasColumnName("Process_ValidityPeriod");

                entity.Property(e => e.ProjectProgram)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("Project_Program");

                entity.Property(e => e.PropCritical).HasColumnName("Prop_Critical");

                entity.Property(e => e.PropReportable)
                    .IsRequired()
                    .HasColumnName("Prop_Reportable")
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.PropSendMails)
                    .IsRequired()
                    .HasColumnName("Prop_SendMails")
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.ServiceCategoryId).HasColumnName("ServiceCategory_ID");

                entity.Property(e => e.ServiceDescription)
                    .IsUnicode(false)
                    .HasColumnName("Service_Description");

                entity.Property(e => e.ServiceId).HasColumnName("Service_ID");

                entity.Property(e => e.ServiceUnit)
                    .HasMaxLength(70)
                    .IsUnicode(false);

                entity.Property(e => e.SignedDataProcessAgreement)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("Signed_Data_Process_Agreement");

                entity.Property(e => e.SignedFrameworkAgreement)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("Signed_Framework_Agreement");

                entity.Property(e => e.Source)
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.SourceId).HasColumnName("Source_ID");

                entity.Property(e => e.SpecialOrder).HasDefaultValueSql("((0))");

                entity.Property(e => e.StatusComment1)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("Status_Comment1");

                entity.Property(e => e.StatusComment2)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("Status_Comment2");

                entity.Property(e => e.StatusDate)
                    .HasColumnType("smalldatetime")
                    .HasColumnName("Status_Date");

                entity.Property(e => e.StatusFinanceDate)
                    .HasColumnType("smalldatetime")
                    .HasColumnName("Status_Finance_Date");

                entity.Property(e => e.StatusFinanceId).HasColumnName("Status_Finance_ID");

                entity.Property(e => e.StatusId).HasColumnName("Status_ID");

                entity.Property(e => e.StatusReasonId).HasColumnName("Status_Reason_ID");

                entity.Property(e => e.Tid)
                    .HasColumnName("TID")
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.TsaId).HasColumnName("TSA_ID");

                entity.Property(e => e.Type)
                    .IsRequired()
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Url)
                    .HasMaxLength(500)
                    .IsUnicode(false)
                    .HasColumnName("URL");

                entity.Property(e => e.Version)
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.VersionFrom).HasColumnType("datetime");

                entity.Property(e => e.VitDomain).HasColumnName("VIT_Domain");

                entity.Property(e => e.VolumeOffered).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.VolumeOrdered).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.VolumePercentage)
                    .HasColumnType("decimal(18, 2)")
                    .HasDefaultValueSql("((100))");
            });

            modelBuilder.Entity<Person>(entity =>
            {
                //entity.HasNoKey();

                entity.HasIndex(e => e.Id, "Persons_002");

                entity.HasIndex(e => e.Comment, "Persons_Comment");

                entity.HasIndex(e => new { e.SourceId, e.Table }, "Persons_Source_IDTabel");

                entity.HasIndex(e => new { e.Table, e.Comment }, "Persons_Table_Comment");

                entity.HasIndex(e => new { e.Table, e.RoleId, e.TableId }, "Persons_Table_RoleID");

                entity.HasIndex(e => e.TableId, "Table_ID");

                entity.HasIndex(e => new { e.RoleId, e.SourceId }, "_dta_index_Persons_5_1360723900__K13_K4");

                entity.HasIndex(e => new { e.SourceId, e.RoleId, e.Table, e.TableId }, "_dta_index_Persons_5_1360723900__K4_K13_K5_K3");

                entity.HasIndex(e => new { e.Table, e.TableId, e.SourceId }, "_dta_index_Persons_5_1360723900__K5_K3_K4");

                entity.HasIndex(e => new { e.Table, e.TableId, e.SourceId }, "_dta_index_Persons_5_1360723900__K5_K3_K4_8");

                entity.HasIndex(e => new { e.Table, e.SourceId, e.RoleId }, "_dta_index_Persons_5_1360723900__K5_K4_K13");

                entity.HasIndex(e => new { e.Table, e.SourceId, e.TableId, e.RoleId }, "_dta_index_Persons_5_1360723900__K5_K4_K3_K13");

                entity.Property(e => e.ChDate).HasColumnType("datetime");

                entity.Property(e => e.ChUser)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Comment)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Id)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("ID");

                entity.Property(e => e.Name)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.RoleId).HasColumnName("Role_ID");

                entity.Property(e => e.SourceId).HasColumnName("Source_ID");

                entity.Property(e => e.Table)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.TableId).HasColumnName("Table_ID");
            });

            modelBuilder.Entity<SLACustomer>(entity =>
            {
               // entity.HasNoKey();

                entity.ToTable("SLA_Customers");

                entity.HasIndex(e => e.IdMa, "SLA_Customers_ID_MA");

                entity.HasIndex(e => new { e.IdSla, e.Id, e.IdLe, e.IdBu, e.Percentage, e.IdMa }, "SLA_Customers_ID_SLA")
                    .IsClustered();

                entity.HasIndex(e => new { e.IdSla, e.IdLe, e.IdMars, e.Id, e.Percentage }, "_dta_index_SLA_Customers_5_121871601__K2_K3_K5_K1_K6");

                entity.HasIndex(e => new { e.IdSla, e.IdMa }, "_dta_index_SLA_Customers_5_121871601__K2_K7");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy).HasDefaultValueSql("((1))");

                entity.Property(e => e.Id).ValueGeneratedOnAdd();

                entity.Property(e => e.IdBu).HasColumnName("ID_BU");

                entity.Property(e => e.IdLe).HasColumnName("ID_LE");

                entity.Property(e => e.IdMa).HasColumnName("ID_MA");

                entity.Property(e => e.IdMars).HasColumnName("ID_MARS");

                entity.Property(e => e.IdSla).HasColumnName("ID_SLA");

                entity.Property(e => e.ModifiedAt).HasColumnType("datetime");

                entity.Property(e => e.Percentage).HasColumnType("decimal(18, 8)");
            });
            modelBuilder.Entity<Local>(entity =>
            {
                entity.Property(e => e.Value1031).HasColumnName("Value 1031");
                entity.Property(e => e.Value1033).HasColumnName("Value 1033");
            });

            //OnModelCreatingPartial(modelBuilder);
        }

        //partial void OnModelCreatingPartial(ModelBuilder modelBuilder);

    }
}

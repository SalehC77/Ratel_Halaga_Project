//using Microsoft.AspNetCore.Identity;
//using Microsoft.EntityFrameworkCore.Metadata.Builders;
//using Microsoft.EntityFrameworkCore;

//namespace Ratel_Api.Data.Configurations
//{
//    public class IdentityUserRoleSeedConfiguration : IEntityTypeConfiguration<IdentityUserRole<string>>
//    {
//        public void Configure(EntityTypeBuilder<IdentityUserRole<string>> builder)
//        {
//            builder.HasData(
//    new IdentityUserRole<string> { UserId = "57b80549-07ab-4853-8b9f-fea285b14743", RoleId = "22222222-2222-2222-2222-222222222222" },
//    new IdentityUserRole<string> { UserId = "98f05d2f-727b-4e8e-8456-cba937a9e3bb", RoleId = "11111111-1111-1111-1111-111111111111" },
//    new IdentityUserRole<string> { UserId = "4c900f69-d007-4665-bd96-bcdae010ecf2", RoleId = "22222222-2222-2222-2222-222222222222" },
//    new IdentityUserRole<string> { UserId = "bf2a5bf8-fd90-4595-90f5-6e9ef9187064", RoleId = "11111111-1111-1111-1111-111111111111" },
//    new IdentityUserRole<string> { UserId = "0edbed9c-1c6a-4ed9-9a31-ffba4fb572b5", RoleId = "22222222-2222-2222-2222-222222222222" },
//    new IdentityUserRole<string> { UserId = "c800daeb-f819-43a6-bcad-57071a6abfb9", RoleId = "11111111-1111-1111-1111-111111111111" },
//    new IdentityUserRole<string> { UserId = "d7f28011-f013-4883-80c4-e23af1d1c83a", RoleId = "22222222-2222-2222-2222-222222222222" },
//    new IdentityUserRole<string> { UserId = "34041b76-f105-439f-a384-d661424a3dc4", RoleId = "11111111-1111-1111-1111-111111111111" },
//    new IdentityUserRole<string> { UserId = "57f6c35e-cee1-400a-a085-f364a013cfc8", RoleId = "22222222-2222-2222-2222-222222222222" },
//    new IdentityUserRole<string> { UserId = "6582ca10-6771-40da-b0e8-bcb03a0d051f", RoleId = "11111111-1111-1111-1111-111111111111" },
//    new IdentityUserRole<string> { UserId = "4e9196a0-6f76-4a71-8c60-c8cd9b8173ea", RoleId = "22222222-2222-2222-2222-222222222222" },
//    new IdentityUserRole<string> { UserId = "abaf0fb0-215a-45b8-af57-1210127a155c", RoleId = "11111111-1111-1111-1111-111111111111" },
//    new IdentityUserRole<string> { UserId = "cb5a3f85-59bd-4644-be83-154fa46781dc", RoleId = "22222222-2222-2222-2222-222222222222" },
//    new IdentityUserRole<string> { UserId = "8749119c-0b9a-4301-b634-6b1eabf41a36", RoleId = "11111111-1111-1111-1111-111111111111" },
//    new IdentityUserRole<string> { UserId = "035efdc3-448c-4df5-9526-7cf4b2a6f6b3", RoleId = "22222222-2222-2222-2222-222222222222" },
//    new IdentityUserRole<string> { UserId = "7fbbe8e9-0358-4627-a72c-439c89c7fea9", RoleId = "11111111-1111-1111-1111-111111111111" },
//    new IdentityUserRole<string> { UserId = "7f5e1ca6-ef64-49e4-bc3a-19f6e2bd69f1", RoleId = "22222222-2222-2222-2222-222222222222" },
//    new IdentityUserRole<string> { UserId = "3c1d1e7c-7272-4ff2-a114-a0d8b7d58ac8", RoleId = "11111111-1111-1111-1111-111111111111" },
//    new IdentityUserRole<string> { UserId = "157460aa-8505-4d1e-9e2a-a9d6bab2a06b", RoleId = "22222222-2222-2222-2222-222222222222" },
//    new IdentityUserRole<string> { UserId = "4061ba4f-46be-4acf-882f-4fc8709e15c5", RoleId = "11111111-1111-1111-1111-111111111111" },
//    new IdentityUserRole<string> { UserId = "1531697c-94c5-40f3-bc92-09bc9091241d", RoleId = "22222222-2222-2222-2222-222222222222" },
//    new IdentityUserRole<string> { UserId = "ae81b5d7-0cc3-491e-80bd-ee1fce937907", RoleId = "11111111-1111-1111-1111-111111111111" },
//    new IdentityUserRole<string> { UserId = "65811616-aac2-4ffb-aaca-4fb863f461b1", RoleId = "22222222-2222-2222-2222-222222222222" },
//    new IdentityUserRole<string> { UserId = "100e16da-2243-4183-8f48-0f97efb66ed1", RoleId = "11111111-1111-1111-1111-111111111111" },
//    new IdentityUserRole<string> { UserId = "16675df8-552b-492a-aadf-cea0826787be", RoleId = "22222222-2222-2222-2222-222222222222" },
//    new IdentityUserRole<string> { UserId = "207a1908-67fd-4b4a-9b29-d9b49124496d", RoleId = "11111111-1111-1111-1111-111111111111" },
//    new IdentityUserRole<string> { UserId = "999a2744-b8f1-48d2-9dba-1ebcdb73d27a", RoleId = "22222222-2222-2222-2222-222222222222" },
//    new IdentityUserRole<string> { UserId = "c4d9456e-d65e-45e1-9cf7-fa14129d5c91", RoleId = "11111111-1111-1111-1111-111111111111" },
//    new IdentityUserRole<string> { UserId = "3344e7e6-77de-453b-ab40-8f494a0348ce", RoleId = "22222222-2222-2222-2222-222222222222" },
//    new IdentityUserRole<string> { UserId = "0fe68163-3dbb-4b06-857f-8772ea6354db", RoleId = "11111111-1111-1111-1111-111111111111" },
//    new IdentityUserRole<string> { UserId = "86036cdc-0a60-433e-a8e4-54d37d158ead", RoleId = "22222222-2222-2222-2222-222222222222" },
//    new IdentityUserRole<string> { UserId = "f557096d-3518-4689-b5a9-82b08857fbd3", RoleId = "11111111-1111-1111-1111-111111111111" },
//    new IdentityUserRole<string> { UserId = "76797180-65a1-4fe6-919d-667b38eb2fdc", RoleId = "22222222-2222-2222-2222-222222222222" },
//    new IdentityUserRole<string> { UserId = "97cd359b-7499-4c8c-a81d-4d833be46978", RoleId = "11111111-1111-1111-1111-111111111111" },
//    new IdentityUserRole<string> { UserId = "a2e6ce37-88ea-4112-b4f6-8126f616b16f", RoleId = "22222222-2222-2222-2222-222222222222" },
//    new IdentityUserRole<string> { UserId = "48c0c9aa-1c23-47f0-b7ec-c31f3ba46783", RoleId = "11111111-1111-1111-1111-111111111111" },
//    new IdentityUserRole<string> { UserId = "f3c1f00b-befa-4208-b1e2-55013a7cd3c5", RoleId = "22222222-2222-2222-2222-222222222222" },
//    new IdentityUserRole<string> { UserId = "6388d8cc-3a0d-4590-8804-29707d802ad1", RoleId = "11111111-1111-1111-1111-111111111111" },
//    new IdentityUserRole<string> { UserId = "1d514eac-2969-43ef-bf53-9842c7b20856", RoleId = "22222222-2222-2222-2222-222222222222" },
//    new IdentityUserRole<string> { UserId = "5fa37b95-f885-48e0-82a0-83eaa897bada", RoleId = "11111111-1111-1111-1111-111111111111" },
//    new IdentityUserRole<string> { UserId = "187ba564-aadf-4327-9ca3-8b1c99c297c7", RoleId = "22222222-2222-2222-2222-222222222222" },
//    new IdentityUserRole<string> { UserId = "da820182-31ac-4f38-869f-903244c6e5d0", RoleId = "11111111-1111-1111-1111-111111111111" },
//    new IdentityUserRole<string> { UserId = "5f0d132f-6d4c-44b4-9a0e-3295b9f1aeeb", RoleId = "22222222-2222-2222-2222-222222222222" },
//    new IdentityUserRole<string> { UserId = "9c8fac9d-2b65-4307-a528-a57fa32977f0", RoleId = "11111111-1111-1111-1111-111111111111" },
//    new IdentityUserRole<string> { UserId = "b01de3b9-e2fd-446f-ae96-712f18318b3d", RoleId = "22222222-2222-2222-2222-222222222222" },
//    new IdentityUserRole<string> { UserId = "f576ba02-284c-4f5d-835c-93c588706fae", RoleId = "11111111-1111-1111-1111-111111111111" },
//    new IdentityUserRole<string> { UserId = "5d15a053-ac62-41bf-baca-4226b03d9533", RoleId = "22222222-2222-2222-2222-222222222222" },
//    new IdentityUserRole<string> { UserId = "386ca0d1-bfd4-4422-9260-fba6845d41cc", RoleId = "11111111-1111-1111-1111-111111111111" },
//    new IdentityUserRole<string> { UserId = "e3e2cff5-6e4b-47c8-a80a-e16b3b88cb14", RoleId = "22222222-2222-2222-2222-222222222222" },
//    new IdentityUserRole<string> { UserId = "4af7bd3e-fcf1-4dc5-8052-af365bc0c5af", RoleId = "11111111-1111-1111-1111-111111111111" }
//);
//        }
//    }
//}

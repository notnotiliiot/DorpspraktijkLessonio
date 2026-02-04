using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RenameTablesToSingular : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CreditTransactions_Clients_ClientId",
                table: "CreditTransactions");

            migrationBuilder.DropForeignKey(
                name: "FK_CreditTransactions_LessonRegistrations_RelatedLessonRegistrationId",
                table: "CreditTransactions");

            migrationBuilder.DropForeignKey(
                name: "FK_LessonRegistrations_Clients_ClientId",
                table: "LessonRegistrations");

            migrationBuilder.DropForeignKey(
                name: "FK_LessonRegistrations_Lessons_LessonId",
                table: "LessonRegistrations");

            migrationBuilder.DropForeignKey(
                name: "FK_LessonRegistrations_MembershipCards_MembershipCardId",
                table: "LessonRegistrations");

            migrationBuilder.DropForeignKey(
                name: "FK_Lessons_Trainers_TrainerId",
                table: "Lessons");

            migrationBuilder.DropForeignKey(
                name: "FK_MembershipCards_Clients_ClientId",
                table: "MembershipCards");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Trainers",
                table: "Trainers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MembershipCards",
                table: "MembershipCards");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Lessons",
                table: "Lessons");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LessonRegistrations",
                table: "LessonRegistrations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CreditTransactions",
                table: "CreditTransactions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Clients",
                table: "Clients");

            migrationBuilder.RenameTable(
                name: "Trainers",
                newName: "Trainer");

            migrationBuilder.RenameTable(
                name: "MembershipCards",
                newName: "MembershipCard");

            migrationBuilder.RenameTable(
                name: "Lessons",
                newName: "Lesson");

            migrationBuilder.RenameTable(
                name: "LessonRegistrations",
                newName: "LessonRegistration");

            migrationBuilder.RenameTable(
                name: "CreditTransactions",
                newName: "CreditTransaction");

            migrationBuilder.RenameTable(
                name: "Clients",
                newName: "Client");

            migrationBuilder.RenameIndex(
                name: "IX_Trainers_Email",
                table: "Trainer",
                newName: "IX_Trainer_Email");

            migrationBuilder.RenameIndex(
                name: "IX_MembershipCards_ClientId",
                table: "MembershipCard",
                newName: "IX_MembershipCard_ClientId");

            migrationBuilder.RenameIndex(
                name: "IX_Lessons_TrainerId",
                table: "Lesson",
                newName: "IX_Lesson_TrainerId");

            migrationBuilder.RenameIndex(
                name: "IX_LessonRegistrations_MembershipCardId",
                table: "LessonRegistration",
                newName: "IX_LessonRegistration_MembershipCardId");

            migrationBuilder.RenameIndex(
                name: "IX_LessonRegistrations_LessonId_ClientId",
                table: "LessonRegistration",
                newName: "IX_LessonRegistration_LessonId_ClientId");

            migrationBuilder.RenameIndex(
                name: "IX_LessonRegistrations_ClientId",
                table: "LessonRegistration",
                newName: "IX_LessonRegistration_ClientId");

            migrationBuilder.RenameIndex(
                name: "IX_CreditTransactions_RelatedLessonRegistrationId",
                table: "CreditTransaction",
                newName: "IX_CreditTransaction_RelatedLessonRegistrationId");

            migrationBuilder.RenameIndex(
                name: "IX_CreditTransactions_CreatedAt",
                table: "CreditTransaction",
                newName: "IX_CreditTransaction_CreatedAt");

            migrationBuilder.RenameIndex(
                name: "IX_CreditTransactions_ClientId",
                table: "CreditTransaction",
                newName: "IX_CreditTransaction_ClientId");

            migrationBuilder.RenameIndex(
                name: "IX_Clients_Email",
                table: "Client",
                newName: "IX_Client_Email");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Trainer",
                table: "Trainer",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MembershipCard",
                table: "MembershipCard",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Lesson",
                table: "Lesson",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LessonRegistration",
                table: "LessonRegistration",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CreditTransaction",
                table: "CreditTransaction",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Client",
                table: "Client",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CreditTransaction_Client_ClientId",
                table: "CreditTransaction",
                column: "ClientId",
                principalTable: "Client",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CreditTransaction_LessonRegistration_RelatedLessonRegistrationId",
                table: "CreditTransaction",
                column: "RelatedLessonRegistrationId",
                principalTable: "LessonRegistration",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Lesson_Trainer_TrainerId",
                table: "Lesson",
                column: "TrainerId",
                principalTable: "Trainer",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LessonRegistration_Client_ClientId",
                table: "LessonRegistration",
                column: "ClientId",
                principalTable: "Client",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LessonRegistration_Lesson_LessonId",
                table: "LessonRegistration",
                column: "LessonId",
                principalTable: "Lesson",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LessonRegistration_MembershipCard_MembershipCardId",
                table: "LessonRegistration",
                column: "MembershipCardId",
                principalTable: "MembershipCard",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MembershipCard_Client_ClientId",
                table: "MembershipCard",
                column: "ClientId",
                principalTable: "Client",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CreditTransaction_Client_ClientId",
                table: "CreditTransaction");

            migrationBuilder.DropForeignKey(
                name: "FK_CreditTransaction_LessonRegistration_RelatedLessonRegistrationId",
                table: "CreditTransaction");

            migrationBuilder.DropForeignKey(
                name: "FK_Lesson_Trainer_TrainerId",
                table: "Lesson");

            migrationBuilder.DropForeignKey(
                name: "FK_LessonRegistration_Client_ClientId",
                table: "LessonRegistration");

            migrationBuilder.DropForeignKey(
                name: "FK_LessonRegistration_Lesson_LessonId",
                table: "LessonRegistration");

            migrationBuilder.DropForeignKey(
                name: "FK_LessonRegistration_MembershipCard_MembershipCardId",
                table: "LessonRegistration");

            migrationBuilder.DropForeignKey(
                name: "FK_MembershipCard_Client_ClientId",
                table: "MembershipCard");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Trainer",
                table: "Trainer");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MembershipCard",
                table: "MembershipCard");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LessonRegistration",
                table: "LessonRegistration");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Lesson",
                table: "Lesson");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CreditTransaction",
                table: "CreditTransaction");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Client",
                table: "Client");

            migrationBuilder.RenameTable(
                name: "Trainer",
                newName: "Trainers");

            migrationBuilder.RenameTable(
                name: "MembershipCard",
                newName: "MembershipCards");

            migrationBuilder.RenameTable(
                name: "LessonRegistration",
                newName: "LessonRegistrations");

            migrationBuilder.RenameTable(
                name: "Lesson",
                newName: "Lessons");

            migrationBuilder.RenameTable(
                name: "CreditTransaction",
                newName: "CreditTransactions");

            migrationBuilder.RenameTable(
                name: "Client",
                newName: "Clients");

            migrationBuilder.RenameIndex(
                name: "IX_Trainer_Email",
                table: "Trainers",
                newName: "IX_Trainers_Email");

            migrationBuilder.RenameIndex(
                name: "IX_MembershipCard_ClientId",
                table: "MembershipCards",
                newName: "IX_MembershipCards_ClientId");

            migrationBuilder.RenameIndex(
                name: "IX_LessonRegistration_MembershipCardId",
                table: "LessonRegistrations",
                newName: "IX_LessonRegistrations_MembershipCardId");

            migrationBuilder.RenameIndex(
                name: "IX_LessonRegistration_LessonId_ClientId",
                table: "LessonRegistrations",
                newName: "IX_LessonRegistrations_LessonId_ClientId");

            migrationBuilder.RenameIndex(
                name: "IX_LessonRegistration_ClientId",
                table: "LessonRegistrations",
                newName: "IX_LessonRegistrations_ClientId");

            migrationBuilder.RenameIndex(
                name: "IX_Lesson_TrainerId",
                table: "Lessons",
                newName: "IX_Lessons_TrainerId");

            migrationBuilder.RenameIndex(
                name: "IX_CreditTransaction_RelatedLessonRegistrationId",
                table: "CreditTransactions",
                newName: "IX_CreditTransactions_RelatedLessonRegistrationId");

            migrationBuilder.RenameIndex(
                name: "IX_CreditTransaction_CreatedAt",
                table: "CreditTransactions",
                newName: "IX_CreditTransactions_CreatedAt");

            migrationBuilder.RenameIndex(
                name: "IX_CreditTransaction_ClientId",
                table: "CreditTransactions",
                newName: "IX_CreditTransactions_ClientId");

            migrationBuilder.RenameIndex(
                name: "IX_Client_Email",
                table: "Clients",
                newName: "IX_Clients_Email");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Trainers",
                table: "Trainers",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MembershipCards",
                table: "MembershipCards",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LessonRegistrations",
                table: "LessonRegistrations",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Lessons",
                table: "Lessons",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CreditTransactions",
                table: "CreditTransactions",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Clients",
                table: "Clients",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CreditTransactions_Clients_ClientId",
                table: "CreditTransactions",
                column: "ClientId",
                principalTable: "Clients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CreditTransactions_LessonRegistrations_RelatedLessonRegistrationId",
                table: "CreditTransactions",
                column: "RelatedLessonRegistrationId",
                principalTable: "LessonRegistrations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LessonRegistrations_Clients_ClientId",
                table: "LessonRegistrations",
                column: "ClientId",
                principalTable: "Clients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LessonRegistrations_Lessons_LessonId",
                table: "LessonRegistrations",
                column: "LessonId",
                principalTable: "Lessons",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LessonRegistrations_MembershipCards_MembershipCardId",
                table: "LessonRegistrations",
                column: "MembershipCardId",
                principalTable: "MembershipCards",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Lessons_Trainers_TrainerId",
                table: "Lessons",
                column: "TrainerId",
                principalTable: "Trainers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MembershipCards_Clients_ClientId",
                table: "MembershipCards",
                column: "ClientId",
                principalTable: "Clients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}

<?php

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    /**
     * Run the migrations.
     */
    public function up(): void
    {

        Schema::create('clients', function (Blueprint $table) {
            $table->id('cli_id');
            $table->string('cli_nom');
            $table->string('cli_prenom');
            $table->string('cli_adresse');
            $table->string('cli_tel');
            $table->string('cli_mail');
            $table->string('cli_niveau_fitness');
            $table->string('cli_mot_de_passe');
            $table->timestamps();
        });
    }

    /**
     * Reverse the migrations.
     */
    public function down(): void
    {
        Schema::dropIfExists('clients');
    }
};

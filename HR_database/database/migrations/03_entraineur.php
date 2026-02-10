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
        Schema::create('entraineurs', function (Blueprint $table) {
            $table->id('ent_id');
            $table->string('ent_nom');
            $table->string('ent_prenom');
            $table->string('ent_mail');
            $table->string('ent_specialite');

            $table->timestamps();
        });
    }

    /**
     * Reverse the migrations.
     */
    public function down(): void
    {
        Schema::dropIfExists('entraineurs');
    }
};

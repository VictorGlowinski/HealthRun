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
        Schema::create('plans', function (Blueprint $table) {
            $table->id('pla_id');
            $table->string('pla_nom');
            $table->string('pla_debut');
            $table->string('pla_fin');
            $table->string('pla_prix');
            $table->unsignedBigInteger('pla_cli_id');
            $table->foreign('pla_cli_id')->references('cli_id')->on('clients');
            $table->unsignedBigInteger('pla_ent_id');
            $table->foreign('pla_ent_id')->references('ent_id')->on('entraineurs');
            $table->timestamps();
        });
    }

    /**
     * Reverse the migrations.
     */
    public function down(): void
    {
        Schema::dropIfExists('plans');
    }
};

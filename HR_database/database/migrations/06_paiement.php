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
        Schema::create('paiements', function (Blueprint $table) {
            $table->id('pai_id');
            $table->string('pai_date');
            $table->string('pai_somme');
            $table->string('pai_statut');
            $table->unsignedBigInteger('pai_cli_id');
            $table->foreign('pai_cli_id')->references('cli_id')->on('clients');
            $table->unsignedBigInteger('pai_ent_id');
            $table->foreign('pai_ent_id')->references('ent_id')->on('entraineurs');
            
            $table->timestamps();
        });
    }

    /**
     * Reverse the migrations.
     */
    public function down(): void
    {
        Schema::dropIfExists('paiements');
    }
};

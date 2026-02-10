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

        Schema::create('progressions', function (Blueprint $table) {
            $table->id('pro_id');
            $table->string('pro_date');
            $table->string('pro_indicateur');
            $table->string('pro_valeur');
            $table->string('pro_temps');
            $table->unsignedBigInteger('pro_cli_id');
            $table->foreign('pro_cli_id')->references('cli_id')->on('clients');
            $table->timestamps();
        });
    }

    /**
     * Reverse the migrations.
     */
    public function down(): void
    {
        Schema::dropIfExists('progressions');
    }
};

<?xml version="1.0" encoding="UTF-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
   <xsl:output method="xml" encoding="utf-8" indent="yes" />
   <xsl:strip-space elements="*"/>

   <!-- Recopie de tous les éléments sauf Albums et Album -->
   <xsl:template match="*[name()!='Albums' and name()!='Album']|@*">
      <xsl:copy>
         <xsl:apply-templates select="*|text()|@*"/>
      </xsl:copy>
   </xsl:template>

  <!-- Autre solution moins évolutive -->
  <!--
  <xsl:template match="CollectionsBD|CollectionBD|Genres|Genre|Auteurs|Auteur|@*">
    <xsl:copy>
      <xsl:apply-templates select="*|text()|@*"/>
    </xsl:copy>
  </xsl:template>
  -->

</xsl:stylesheet>
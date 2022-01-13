<?xml version="1.0" encoding="UTF-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
   <xsl:output method="xml" encoding="utf-8" indent="yes" />
   <xsl:strip-space elements="*"/>

   <xsl:template match="CollectionsBD">
      <xsl:copy>
         <xsl:apply-templates />
      </xsl:copy>
   </xsl:template>

   <xsl:template match="CollectionBD">
      <xsl:element name="CollectionBD">
         <xsl:attribute name="Nom">
            <xsl:value-of select="@Nom"/>
         </xsl:attribute>
         <xsl:attribute name="Auteur">
            <xsl:value-of select="Auteurs/Auteur[1]"/>
         </xsl:attribute>
         <xsl:attribute name="Genre">
            <xsl:value-of select="Genres/Genre[1]"/>
         </xsl:attribute>         
         <xsl:attribute name="NbAlbums">
            <!--<xsl:value-of select="Albums/Album[last()]/@Id"/>-->
				<xsl:value-of select="count(Albums/Album)"/>
         </xsl:attribute>          
      </xsl:element>
   </xsl:template>

</xsl:stylesheet>